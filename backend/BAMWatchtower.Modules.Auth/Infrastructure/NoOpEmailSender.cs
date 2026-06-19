using Microsoft.AspNetCore.Identity;

namespace BAMWatchtower.Modules.Auth.Infrastructure;

/// <summary>
/// No-op email sender for IEmailSender&lt;TUser&gt; (required by MapIdentityApi).
/// Replace with a real implementation (SendGrid, SMTP…) when email flows are needed.
/// </summary>
public class NoOpEmailSender<TUser> : IEmailSender<TUser> where TUser : class
{
    public Task SendConfirmationLinkAsync(TUser user, string email, string confirmationLink) =>
        Task.CompletedTask;

    public Task SendPasswordResetLinkAsync(TUser user, string email, string resetLink) =>
        Task.CompletedTask;

    public Task SendPasswordResetCodeAsync(TUser user, string email, string resetCode) =>
        Task.CompletedTask;
}
