using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using QuitTracker.Service.Helpers;
namespace QuitTracker.Service.IServices
{
    public interface IMailService
    {
        Task SendEmailAsync(MailRequest mailRequest, string mailbody);
        Task SendGroupEmailAsync(GroupMailRequest mailRequest, string mailBody);
    }
}
