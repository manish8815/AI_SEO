using System.Net;
using System.Net.Mail;
using Microsoft.Extensions.Options;
using PulseGEO.Configuration;

namespace PulseGEO.Services;

public class EmailNotificationService : IEmailNotificationService
{
    private readonly SmtpSettings _smtpSettings;
    private readonly ILogger<EmailNotificationService> _logger;

    public EmailNotificationService(IOptions<SmtpSettings> smtpOptions, ILogger<EmailNotificationService> logger)
    {
        _smtpSettings = smtpOptions.Value;
        _logger = logger;
    }

    public Task SendWelcomeVerificationEmailAsync(string toEmail, string fullName, string confirmationLink)
    {
        var subject = "Welcome to PulseGEO — Verify Your Email";
        var body = BuildHtmlEmail(
            "Welcome to PulseGEO",
            $"""
            <p>Hi <strong>{WebUtility.HtmlEncode(fullName)}</strong>,</p>
            <p>Thank you for registering with PulseGEO, India's premier Generative Engine Optimization platform.</p>
            <p>Please verify your email address to activate your account and start optimizing your brand's AI visibility.</p>
            <p style="text-align:center;margin:32px 0;">
                <a href="{confirmationLink}" style="background:#6366f1;color:#fff;padding:14px 28px;border-radius:8px;text-decoration:none;font-weight:600;">
                    Verify Email Address
                </a>
            </p>
            <p style="color:#94a3b8;font-size:13px;">If you did not create this account, please ignore this email.</p>
            """);

        return SendEmailAsync(toEmail, subject, body, "WelcomeVerification");
    }

    public Task SendPasswordResetEmailAsync(string toEmail, string fullName, string resetLink)
    {
        var subject = "PulseGEO — Password Reset Request";
        var body = BuildHtmlEmail(
            "Password Restoration",
            $"""
            <p>Hi <strong>{WebUtility.HtmlEncode(fullName)}</strong>,</p>
            <p>We received a request to reset your PulseGEO account password.</p>
            <p>Click the button below to set a new password. This link is single-use and expires in 24 hours.</p>
            <p style="text-align:center;margin:32px 0;">
                <a href="{resetLink}" style="background:#6366f1;color:#fff;padding:14px 28px;border-radius:8px;text-decoration:none;font-weight:600;">
                    Reset Password
                </a>
            </p>
            <p style="color:#94a3b8;font-size:13px;">If you did not request a password reset, you can safely ignore this email.</p>
            """);

        return SendEmailAsync(toEmail, subject, body, "PasswordReset");
    }

    public Task SendCriticalScoreDropAlertAsync(string toEmail, string organizationName, string brandName, int newScore, string resultsLink)
    {
        var subject = $"⚠ Critical Alert: {brandName} AI Share of Voice Below 20%";
        var body = BuildHtmlEmail(
            "Critical Drop Warning",
            $"""
            <p>Hi <strong>{WebUtility.HtmlEncode(organizationName)}</strong> team,</p>
            <p>Your latest GEO audit for <strong>{WebUtility.HtmlEncode(brandName)}</strong> detected a critical ranking slip.</p>
            <div style="background:#1e1b4b;border:1px solid #ef4444;border-radius:12px;padding:20px;margin:24px 0;text-align:center;">
                <p style="margin:0;color:#fca5a5;font-size:14px;text-transform:uppercase;letter-spacing:1px;">Current AI Share of Voice</p>
                <p style="margin:8px 0 0;font-size:48px;font-weight:700;color:#ef4444;">{newScore}%</p>
            </div>
            <p>Your brand visibility across ChatGPT, Gemini, and Perplexity has fallen below the 20% critical threshold. Immediate action is recommended.</p>
            <p style="text-align:center;margin:32px 0;">
                <a href="{resultsLink}" style="background:#ef4444;color:#fff;padding:14px 28px;border-radius:8px;text-decoration:none;font-weight:600;">
                    View Fix Checklist
                </a>
            </p>
            """);

        return SendEmailAsync(toEmail, subject, body, "CriticalScoreDrop");
    }

    private static string BuildHtmlEmail(string title, string content)
    {
        return $"""
            <!DOCTYPE html>
            <html>
            <head><meta charset="utf-8"></head>
            <body style="margin:0;padding:0;background:#0f172a;font-family:'Segoe UI',Arial,sans-serif;">
                <table width="100%" cellpadding="0" cellspacing="0" style="background:#0f172a;padding:40px 20px;">
                    <tr><td align="center">
                        <table width="600" cellpadding="0" cellspacing="0" style="background:#1e293b;border-radius:16px;overflow:hidden;">
                            <tr><td style="background:linear-gradient(135deg,#6366f1,#8b5cf6);padding:24px 32px;">
                                <h1 style="margin:0;color:#fff;font-size:22px;">PulseGEO</h1>
                                <p style="margin:4px 0 0;color:#e0e7ff;font-size:13px;">Generative Engine Optimization for Indian Brands</p>
                            </td></tr>
                            <tr><td style="padding:32px;color:#e2e8f0;font-size:15px;line-height:1.6;">
                                <h2 style="margin:0 0 16px;color:#f8fafc;font-size:20px;">{WebUtility.HtmlEncode(title)}</h2>
                                {content}
                            </td></tr>
                            <tr><td style="padding:20px 32px;background:#0f172a;color:#64748b;font-size:12px;text-align:center;">
                                © {DateTime.UtcNow.Year} PulseGEO · Made for India 🇮🇳
                            </td></tr>
                        </table>
                    </td></tr>
                </table>
            </body>
            </html>
            """;
    }

    private async Task SendEmailAsync(string toEmail, string subject, string htmlBody, string emailType)
    {
        if (_smtpSettings.UseConsoleLogging || string.IsNullOrWhiteSpace(_smtpSettings.Host))
        {
            _logger.LogInformation(
                "[EMAIL:{EmailType}] To: {ToEmail} | Subject: {Subject}\n--- HTML Body ---\n{Body}",
                emailType, toEmail, subject, htmlBody);
            await Task.CompletedTask;
            return;
        }

        using var client = new SmtpClient(_smtpSettings.Host, _smtpSettings.Port)
        {
            EnableSsl = _smtpSettings.EnableSsl,
            Credentials = new NetworkCredential(_smtpSettings.Username, _smtpSettings.Password)
        };

        using var message = new MailMessage
        {
            From = new MailAddress(_smtpSettings.FromEmail, _smtpSettings.FromName),
            Subject = subject,
            Body = htmlBody,
            IsBodyHtml = true
        };
        message.To.Add(toEmail);

        await client.SendMailAsync(message);
        _logger.LogInformation("Email sent: {EmailType} to {ToEmail}", emailType, toEmail);
    }
}
