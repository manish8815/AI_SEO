namespace PulseGEO.Configuration;

public class SmtpSettings
{
    public const string SectionName = "Smtp";

    public string Host { get; set; } = string.Empty;
    public int Port { get; set; } = 587;
    public string Username { get; set; } = string.Empty;
    public string Password { get; set; } = string.Empty;
    public string FromEmail { get; set; } = "noreply@pulsegeo.in";
    public string FromName { get; set; } = "PulseGEO";
    public bool EnableSsl { get; set; } = true;
    public bool UseConsoleLogging { get; set; } = true;
}
