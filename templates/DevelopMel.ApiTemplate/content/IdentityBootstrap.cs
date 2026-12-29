using DevelopMel.Tools.Identity.Persistence;
using DevelopMel.Tools.Identity;
using DevelopMel.Tools.Identity.Authentication;
using Microsoft.AspNetCore.Identity;
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.Hosting;
using Microsoft.EntityFrameworkCore;
using ApiTemplateNamespace;

namespace ApiTemplateNamespace;

internal static class IdentityBootstrap
{
    internal static async Task<int> RunAsync(string[] args)
    {
        if (args is not ["catalog"] and not ["prepare", var _] and not ["provision", var _] and not ["invite", var _])
        {
            Console.Error.WriteLine("Uso: bootstrap catalog | bootstrap prepare <guid> | bootstrap provision <guid> | bootstrap invite <correo>.");
            return 2;
        }
        var request = Parse(args);
        if (request is null)
            return 2;
        try
        {
            var builder = Host.CreateApplicationBuilder();
            builder.Logging.ClearProviders();
            var approval = builder.Configuration.GetSection("Identity:Bootstrap");
            if (request.Value.Operation == IdentityBootstrapOperation.IssueInvitation &&
                (args is not ["invite", var requestedEmail] ||
                 !string.Equals(requestedEmail, approval["Email"], StringComparison.Ordinal)))
            {
                Console.Error.WriteLine("El correo de invitación debe coincidir exactamente con el destinatario aprobado.");
                return 1;
            }
            var operatorName = $@"{Environment.UserDomainName}\{Environment.UserName}";
            var authority = new BootstrapAuthority(approval, operatorName);
            if (await authority.GetAuthorizedOperatorAsync(request.Value, default) is null)
            {
                Console.Error.WriteLine("La operación de aprovisionamiento no está autorizada.");
                return 1;
            }
            var connection = builder.Configuration.GetConnectionString("IdentityDb")
                ?? throw new InvalidOperationException("Debe configurarse ConnectionStrings:IdentityDb.");
            builder.Services.AddIdentityPersistence(options => options.UseNpgsql(connection))
                .AddIdentityComponent(builder.Configuration)
                .AddIdentitySessions(options => options.EnableEmailConfirmation = true);
            builder.Services.AddSingleton<IIdentitySessionScope, UnscopedIdentitySession>();
            builder.Services.AddSingleton<IdentityMailDelivery>();
            builder.Services.AddSingleton<IIdentityPasswordRecoveryDelivery>(services => services.GetRequiredService<IdentityMailDelivery>());
            builder.Services.AddSingleton<IIdentityEmailConfirmationDelivery>(services => services.GetRequiredService<IdentityMailDelivery>());
            builder.Services.AddSingleton<IIdentityInvitationDelivery>(services => services.GetRequiredService<IdentityMailDelivery>());
            builder.Services.AddSingleton<IIdentityBootstrapAuthority>(authority);
            using var host = builder.Build();
            await using var scope = host.Services.CreateAsyncScope();
            var bootstrap = scope.ServiceProvider.GetRequiredService<IdentityPersistenceBootstrap>();
            switch (request.Value.Operation)
            {
                case IdentityBootstrapOperation.InitializeCatalog:
                    await bootstrap.InitializeCatalogAsync();
                    break;
                case IdentityBootstrapOperation.PrepareInitialIdentity:
                    var name = approval["UserName"];
                    var email = approval["Email"];
                    if (string.IsNullOrWhiteSpace(name) || string.IsNullOrWhiteSpace(email) || Console.IsInputRedirected)
                        throw new InvalidOperationException("Prepare requiere nombre, correo aprobados y consola interactiva.");
                    var password = ReadPassword("Contraseña inicial: ");
                    if (password.Length == 0 || !string.Equals(password, ReadPassword("Confirmar contraseña: "), StringComparison.Ordinal))
                        throw new InvalidOperationException("La confirmación de contraseña no coincide.");
                    var user = new ApplicationUser { Id = request.Value.IdentityUserId!.Value, UserName = name, Email = email };
                    var manager = scope.ServiceProvider.GetRequiredService<UserManager<ApplicationUser>>();
                    foreach (var validator in manager.PasswordValidators)
                        if (!(await validator.ValidateAsync(manager, user, password)).Succeeded)
                            throw new InvalidOperationException("La contraseña no cumple la política de Identity.");
                    await bootstrap.PrepareInitialIdentityAsync(user.Id, name, email);
                    var created = await manager.FindByIdAsync(user.Id.ToString("D"));
                    if (created is null || !(await manager.AddPasswordAsync(created, password)).Succeeded)
                        throw new InvalidOperationException("La preparación terminó sin completar la contraseña.");
                    break;
                case IdentityBootstrapOperation.ProvisionInitialSuperAdmin:
                    await bootstrap.ProvisionInitialSuperAdminAsync(request.Value.IdentityUserId!.Value, null);
                    break;
                case IdentityBootstrapOperation.IssueInvitation:
                    await scope.ServiceProvider.GetRequiredService<IdentityInvitationService>()
                        .IssueAsync(approval["Email"] ?? throw new InvalidOperationException("Falta el correo aprobado."), null);
                    break;
            }
            Console.WriteLine("Operación de aprovisionamiento completada.");
            return 0;
        }
        catch (Exception)
        {
            Console.Error.WriteLine("Falló el aprovisionamiento. Compruebe autorización y configuración operativa.");
            return 1;
        }
    }

    private static IdentityBootstrapRequest? Parse(string[] args)
    {
        if (args is ["catalog"])
            return new(IdentityBootstrapOperation.InitializeCatalog, null, null);
        if (args is ["invite", var email] && !string.IsNullOrWhiteSpace(email) && email.Length <= 256)
            return new(IdentityBootstrapOperation.IssueInvitation, null, null);
        if (args is [var operation, var text] && Guid.TryParseExact(text, "D", out var id) && id != Guid.Empty)
            return operation switch
            {
                "prepare" => new(IdentityBootstrapOperation.PrepareInitialIdentity, null, id),
                "provision" => new(IdentityBootstrapOperation.ProvisionInitialSuperAdmin, null, id),
                _ => null
            };
        return null;
    }

    private static string ReadPassword(string prompt)
    {
        Console.Error.Write(prompt);
        var chars = new char[1024];
        var length = 0;
        try
        {
            while (true)
            {
                var key = Console.ReadKey(intercept: true);
                if (key.Key == ConsoleKey.Enter)
                    return new string(chars, 0, length);
                if (key.Key == ConsoleKey.Backspace && length > 0)
                    chars[--length] = '\0';
                else if (!char.IsControl(key.KeyChar))
                {
                    if (length == chars.Length)
                        throw new InvalidOperationException("La contraseña excede el límite de entrada.");
                    chars[length++] = key.KeyChar;
                }
            }
        }
        finally
        {
            Array.Clear(chars);
            Console.Error.WriteLine();
        }
    }

    private sealed class BootstrapAuthority(IConfiguration approval, string operatorName) : IIdentityBootstrapAuthority
    {
        public ValueTask<string?> GetAuthorizedOperatorAsync(IdentityBootstrapRequest request, CancellationToken cancellationToken)
        {
            cancellationToken.ThrowIfCancellationRequested();
            var configuredOperation = approval["Operation"];
            var configuredSubject = approval["Subject"];
            var exact = configuredOperation == "invite" && configuredSubject is null
                ? new IdentityBootstrapRequest?(new(IdentityBootstrapOperation.IssueInvitation, null, null))
                : Parse([configuredOperation ?? "", configuredSubject ?? ""]);
            if (request.Operation == IdentityBootstrapOperation.InitializeCatalog &&
                approval["Operation"] == "catalog" && approval["Subject"] is null)
                return ValueTask.FromResult<string?>(string.Equals(approval["Operator"], operatorName, StringComparison.Ordinal) ? operatorName : null);
            return ValueTask.FromResult<string?>(exact == request &&
                string.Equals(approval["Operator"], operatorName, StringComparison.Ordinal) ? operatorName : null);
        }
    }
}
