using Microsoft.Extensions.Configuration;

namespace RDService.Implement;

public class EmailService : IEmailService
{
    private readonly IConfiguration _configuration;

    public EmailService(IConfiguration configuration)
    {
        _configuration = configuration;
    }

    public Task SendAsync(string toEmail, string subject, string content, bool isHtml = true)
    {
        var settings = _configuration.GetSection("AppSettings");
        if (!int.TryParse(settings["SMTPPort"], out var port) || port is < 1 or > 65535)
            throw new InvalidOperationException("AppSettings:SMTPPort không hợp lệ.");

        var username = RequiredSetting(settings, "MasterEmailUser");
        var mail = new Mail
        {
            SMTPServer = RequiredSetting(settings, "SMTPServer"),
            SMTPPort = port,
            UserName = username,
            Password = RequiredSetting(settings, "MasterEmailPassword"),
            MailFrom = username,
            Display = RequiredSetting(settings, "MasterEmailDisplay"),
            MailTo = toEmail,
            Subject = subject,
            Content = content,
            IsMailBodyHtml = isHtml ? 1 : 0,
            EnableTls = true,
            IgnoreCertificateErrors = false,
        };

        return MailHelper.SendMailAsync(mail);
    }

    private static string RequiredSetting(IConfigurationSection settings, string key)
    {
        var value = settings[key];
        if (string.IsNullOrWhiteSpace(value))
            throw new InvalidOperationException($"Thiếu cấu hình {settings.Path}:{key}.");
        return value;
    }
}
