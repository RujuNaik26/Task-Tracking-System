using Microsoft.AspNetCore.Identity.UI.Services;

namespace TaskTrack.Models
{
    public class EmailSender : IEmailSender
    {
        public Task SendEmailAsync(string email, string subject, string htmlMessage)
        {
            // Log or skip actual email sending for development
            return Task.CompletedTask;
        }
    }
}

//using Microsoft.AspNetCore.Identity.UI.Services;
//using System.Threading.Tasks;

//namespace TaskTrack.Services
//{
//    public class EmailSender : IEmailSender
//    {
//        public Task SendEmailAsync(string email, string subject, string htmlMessage)
//        {
//            // Log or skip actual email sending for development
//            return Task.CompletedTask;
//        }
//    }
//}
