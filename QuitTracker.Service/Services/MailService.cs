//using MimeKit;
//using MailKit.Net.Smtp;
//using MailKit.Security;
using Microsoft.Extensions.Options;
using QuitTracker.Service.Helpers;
using QuitTracker.Service.IServices;
using System.Net.Mail;
namespace QuitTracker.Service.Services
{
    public class MailService : IMailService
    {
        private readonly MailSettings _mailSettings;
        public MailService(IOptions<MailSettings> mailSettings)
        {
            _mailSettings = mailSettings.Value;
        }

        public async Task SendEmailAsync(MailRequest mailRequest, string mailBody)
        {
            try
            {
                //var email = new MimeMessage();
                //var encryptedMail = EnryptString(_mailSettings.Mail);
                //email.Sender = MailboxAddress.Parse(_mailSettings.Mail);
                //email.To.Add(MailboxAddress.Parse(mailRequest.ToEmail));
                //email.Subject = mailRequest.Subject;
                //var builder = new BodyBuilder();
                //builder.HtmlBody = mailBody;
                //email.Body = builder.ToMessageBody();

                //using var smtp = new SmtpClient();
                //var host = EnryptString(_mailSettings.Host);
                //var password = EnryptString(_mailSettings.Password);
                //smtp.Connect(_mailSettings.Host, _mailSettings.Port);
                ////smtp.Authenticate(_mailSettings.Mail, _mailSettings.Password);
                //smtp.Authenticate(_mailSettings.UserName, _mailSettings.Password);
                //await smtp.SendAsync(email);
                //smtp.Disconnect(true);
                MailMessage m_Message = new()
                {
                    From = new MailAddress(_mailSettings.Mail, _mailSettings.DisplayName),
                    Subject = mailRequest.Subject,
                    IsBodyHtml = true,
                    Body = mailBody
                };

                using SmtpClient smtpClient = new();
                smtpClient.Host = _mailSettings.Host;
                smtpClient.EnableSsl = true;

                if (!string.IsNullOrEmpty(_mailSettings.UserName))
                {
                    smtpClient.UseDefaultCredentials = false;
                    smtpClient.Credentials = new System.Net.NetworkCredential(_mailSettings.UserName, _mailSettings.Password);
                }
                //int iport = 0;
                //bool isNumeric = int.TryParse(sSmtpPort, out iport);
                //if (isNumeric)
                //{
                smtpClient.Port = _mailSettings.Port;
                //}
                //foreach (string sEmailAddress in EmailAddresses)
                //{
                //    if (!string.IsNullOrEmpty(sEmailAddress))
                //    {
                m_Message.To.Clear();
                m_Message.To.Add(mailRequest.ToEmail);
                smtpClient.Send(m_Message);
                //    }
                //}
            }
            catch (Exception ex)
            {
            }

        }
        public async Task SendGroupEmailAsync(GroupMailRequest mailRequest, string mailBody)
        {
            try
            {
                MailMessage m_Message = new()
                {
                    From = new MailAddress(_mailSettings.Mail, _mailSettings.DisplayName),
                    Subject = mailRequest.Subject,
                    IsBodyHtml = true,
                    Body = mailBody
                };

                using SmtpClient smtpClient = new();
                smtpClient.Host = _mailSettings.Host;
                smtpClient.EnableSsl = true;

                if (!string.IsNullOrEmpty(_mailSettings.UserName))
                {
                    smtpClient.UseDefaultCredentials = false;
                    smtpClient.Credentials = new System.Net.NetworkCredential(_mailSettings.UserName, _mailSettings.Password);
                }
                //int iport = 0;
                //bool isNumeric = int.TryParse(sSmtpPort, out iport);
                //if (isNumeric)
                //{
                smtpClient.Port = _mailSettings.Port;
                //}
                //foreach (string sEmailAddress in EmailAddresses)
                //{
                //    if (!string.IsNullOrEmpty(sEmailAddress))
                //    {
                m_Message.To.Clear();

                foreach (string toEmail in mailRequest.ToEmails)
                {
                    m_Message.To.Add(toEmail);
                }
                m_Message.CC.Add(mailRequest.CCEmail);
                smtpClient.Send(m_Message);
                //    }
                //}
            }
            catch (Exception ex)
            {
                throw ex;
            }

        }

        public string EnryptString(string strEncrypted)
        {
            byte[] b = System.Text.ASCIIEncoding.ASCII.GetBytes(strEncrypted);
            string encrypted = Convert.ToBase64String(b);
            return encrypted;
        }
    }
}
