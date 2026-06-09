namespace PulseGEO.Services;

public interface IEmailNotificationService
{
    Task SendWelcomeVerificationEmailAsync(string toEmail, string fullName, string confirmationLink);
    Task SendPasswordResetEmailAsync(string toEmail, string fullName, string resetLink);
    Task SendCriticalScoreDropAlertAsync(string toEmail, string organizationName, string brandName, int newScore, string resultsLink);
}
