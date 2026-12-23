using System;
using System.Net;
using System.Net.Mail;
using System.Threading.Tasks;

namespace Helper
{
    public class MailHelper
    {
        public static void SendMail(Mail mail)
        {
            try
            {
                using (var smail = new MailMessage())
                {
                    if (mail.IsMailBodyHtml == 1)
                        smail.IsBodyHtml = true;
                    else
                        smail.IsBodyHtml = false;

                    smail.BodyEncoding = System.Text.Encoding.UTF8;
                    smail.From = new MailAddress(mail.MailFrom, mail.Display);

                    foreach (string toMailAddress in mail.MailTo.Split(','))
                    {
                        if (!string.IsNullOrEmpty(toMailAddress))
                        {
                            smail.To.Add(new MailAddress(toMailAddress.Trim()));
                        }
                    }

                    smail.Subject = mail.Subject;
                    smail.Body = mail.Content;
                    smail.Priority = MailPriority.High;

                    using (var client = new SmtpClient())
                    {
                        client.Host = mail.SMTPServer;
                        client.Port = mail.SMTPPort;

                        // Cấu hình TLS (không phải SSL)
                        if (mail.EnableTls)
                        {
                            client.EnableSsl = true; // TLS sử dụng EnableSsl = true
                        }
                        else
                        {
                            client.EnableSsl = false;
                        }

                        client.DeliveryMethod = SmtpDeliveryMethod.Network;
                        client.Credentials = new NetworkCredential(mail.UserName, mail.Password);

                        // Bỏ qua validation certificate cho môi trường test
                        if (mail.IgnoreCertificateErrors)
                        {
                            ServicePointManager.ServerCertificateValidationCallback +=
                                (sender, certificate, chain, sslPolicyErrors) => true;
                        }

                        client.Send(smail);
                    }
                }
            }
            catch (Exception ex)
            {
                Console.WriteLine($"Send mail error: {ex.Message}");
                throw;
            }
        }

        public static async Task SendMailAsync(Mail mail)
        {
            try
            {
                using (var smail = new MailMessage())
                {
                    if (mail.IsMailBodyHtml == 1)
                        smail.IsBodyHtml = true;
                    else
                        smail.IsBodyHtml = false;

                    smail.BodyEncoding = System.Text.Encoding.UTF8;
                    smail.From = new MailAddress(mail.MailFrom, mail.Display);

                    foreach (string toMailAddress in mail.MailTo.Split(','))
                    {
                        if (!string.IsNullOrEmpty(toMailAddress))
                        {
                            smail.To.Add(new MailAddress(toMailAddress.Trim()));
                        }
                    }

                    smail.Subject = mail.Subject;
                    smail.Body = mail.Content;
                    smail.Priority = MailPriority.High;

                    using (var client = new SmtpClient())
                    {
                        client.Host = mail.SMTPServer;
                        client.Port = mail.SMTPPort;
                        client.EnableSsl = mail.EnableTls;
                        client.DeliveryMethod = SmtpDeliveryMethod.Network;
                        client.Credentials = new NetworkCredential(mail.UserName, mail.Password);

                        if (mail.IgnoreCertificateErrors)
                        {
                            ServicePointManager.ServerCertificateValidationCallback +=
                                (sender, certificate, chain, sslPolicyErrors) => true;
                        }

                        await client.SendMailAsync(smail);
                    }
                }
            }
            catch (Exception ex)
            {
                Console.WriteLine($"Send mail error: {ex.Message}");
                throw;
            }
        }
    }
}