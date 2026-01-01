using Microsoft.AspNetCore.Identity.UI.Services;
using System.Threading.Tasks;

namespace CarAuctionApp.Services
{
    public class EmailSender : IEmailSender
    {
        public Task SendEmailAsync(string email, string subject, string htmlMessage)
        {
            // لا نفعل شيء (للتطوير فقط)
            return Task.CompletedTask;
        }
    }
}
