using System.Threading.Tasks;

namespace BRS.BLL.Interfaces.Notifications
{
    public interface IEmailService
    {
        Task SendEmailAsync(string subject, string body);
    }
}
    