using System.Threading.Tasks;

namespace BRS.BLL.Interfaces
{
    public interface IEmailService
    {
        Task SendEmailAsync(string subject, string body);
    }
}
    