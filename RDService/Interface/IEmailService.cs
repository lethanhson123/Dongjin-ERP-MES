using Helper.Model;

namespace RDService.Interface;

public interface IEmailService
{
    Task SendAsync(string toEmail, string subject, string content, bool isHtml = true);
}
