namespace AzureAuth.Api.Services;

public interface IEmailSender
{
    Task SendConfirmationEmailAsync(string email, string confirmationToken, string confirmationUrl);
    Task SendPasswordResetEmailAsync(string email, string resetToken, string resetUrl);
    
}