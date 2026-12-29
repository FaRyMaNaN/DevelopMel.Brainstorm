//#if (conIdentidad)
using DevelopMel.Tools.Identity;
using DevelopMel.Tools.Identity.Authentication;
using DevelopMel.Tools.Identity.Endpoints;
using DevelopMel.Tools.Identity.Persistence;
using Microsoft.EntityFrameworkCore;
using ApiTemplateNamespace;
//#endif
//#if (conIdentidadLocal)
if (args is ["bootstrap", .. var operation])
    return await IdentityBootstrap.RunAsync(operation);
//#endif

var builder = WebApplication.CreateBuilder(args);
builder.Services.AddOpenApi();
//#if (conIdentidad)
var identityConnection = builder.Configuration.GetConnectionString("IdentityDb")
    ?? throw new InvalidOperationException("Debe configurarse ConnectionStrings:IdentityDb.");
builder.Services
    .AddIdentityPersistence(options => options.UseNpgsql(identityConnection))
    .AddIdentityComponent(builder.Configuration)
    .AddIdentitySessions(options => options.EnableEmailConfirmation = true);
builder.Services.AddSingleton<IdentityMailDelivery>();
builder.Services.AddSingleton<IIdentityPasswordRecoveryDelivery>(services => services.GetRequiredService<IdentityMailDelivery>());
builder.Services.AddSingleton<IIdentityEmailConfirmationDelivery>(services => services.GetRequiredService<IdentityMailDelivery>());
builder.Services.AddSingleton<IIdentityInvitationDelivery>(services => services.GetRequiredService<IdentityMailDelivery>());
//#if (conIdentidadLocal)
builder.Services.AddSingleton<IIdentitySessionScope, UnscopedIdentitySession>();
//#endif
builder.Services.AddIdentityEndpoints(options =>
{
    options.Enabled = IdentityEndpoint.Login | IdentityEndpoint.Refresh | IdentityEndpoint.Logout |
        IdentityEndpoint.LogoutAll | IdentityEndpoint.Session | IdentityEndpoint.ChangePassword |
        IdentityEndpoint.RequestEmailConfirmation | IdentityEndpoint.ConfirmEmail;
    options.EnableInvitationAcceptance = false;
});
//#if (conIdentidadMultitenant)
// Registre aquí IIdentitySessionScope e IIdentityBootstrapAuthority implementados por el host.
//#endif
//#endif

var app = builder.Build();

if (app.Environment.IsDevelopment())
{
    app.MapOpenApi();
    app.UseSwaggerUI(options =>
    {
        options.SwaggerEndpoint("/openapi/v1.json", "API v1");
    });
}

app.MapGet("/", () => Results.Ok(new { mensaje = "API disponible" }));
//#if (conIdentidad)
app.UseRateLimiter();
app.UseAuthentication();
app.UseAuthorization();
app.MapIdentityEndpoints();
//#endif

await app.RunAsync();
return 0;
