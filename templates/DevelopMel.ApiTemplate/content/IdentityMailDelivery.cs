using DevelopMel.Tools.Identity.Authentication;
using DevelopMel.Tools.Identity.Persistence;
using MailKit;
using MailKit.Security;
using MimeKit;

namespace ApiTemplateNamespace;

internal sealed class IdentityMailDelivery(IConfiguration configuration) :
    IIdentityPasswordRecoveryDelivery, IIdentityEmailConfirmationDelivery, IIdentityInvitationDelivery
{
    Task IIdentityPasswordRecoveryDelivery.DeliverAsync(string confirmedEmail, string resetToken, CancellationToken cancellationToken) =>
        SendAsync(confirmedEmail, "Recuperación de contraseña", $"Token de recuperación: {resetToken}", cancellationToken);

    Task IIdentityEmailConfirmationDelivery.DeliverAsync(string email, string confirmationToken, CancellationToken cancellationToken) =>
        SendAsync(email, "Confirmación de correo", $"Token de confirmación: {confirmationToken}", cancellationToken);

    Task IIdentityInvitationDelivery.DeliverAsync(string email, string invitationToken, CancellationToken cancellationToken) =>
        SendAsync(email, "Invitación", $"Token de invitación: {invitationToken}", cancellationToken);

    private async Task SendAsync(string recipient, string subject, string body, CancellationToken cancellationToken)
    {
        var host = Required("Smtp:Host");
        var from = Required("Smtp:FromAddress");
        var port = configuration.GetValue<int?>("Smtp:Port")
            ?? throw new InvalidOperationException("Debe configurarse Smtp:Port.");
        if (port is < 1 or > 65535)
            throw new InvalidOperationException("Smtp:Port no es válido.");
        var userName = configuration["Smtp:UserName"];
        var password = configuration["Smtp:Password"];
        if (string.IsNullOrWhiteSpace(userName) != string.IsNullOrWhiteSpace(password))
            throw new InvalidOperationException("Smtp:UserName y Smtp:Password deben configurarse juntos.");

        var message = new MimeMessage();
        message.From.Add(MailboxAddress.Parse(from));
        message.To.Add(MailboxAddress.Parse(recipient));
        message.Subject = subject;
        message.Body = new TextPart("plain") { Text = body };
        using var client = new MailKit.Net.Smtp.SmtpClient();
        await client.ConnectAsync(host, port, SecureSocketOptions.StartTls, cancellationToken);
        if (!string.IsNullOrWhiteSpace(userName))
            await client.AuthenticateAsync(userName, password!, cancellationToken);
        await client.SendAsync(FormatOptions.Default, message, cancellationToken);
        await client.DisconnectAsync(true, cancellationToken);
    }

    private string Required(string key) =>
        !string.IsNullOrWhiteSpace(configuration[key])
            ? configuration[key]!
            : throw new InvalidOperationException($"Debe configurarse {key}.");
}
