using System.Threading.Tasks;

namespace Notification.Application.Interfaces
{
    /// <summary>
    /// Defines the contract for dispatching notification emails.
    /// </summary>
    public interface IEmailService
    {
        /// <summary>
        /// Sends an email notification asynchronously.
        /// </summary>
        /// <param name="to">The recipient's email address.</param>
        /// <param name="subject">The email subject.</param>
        /// <param name="body">The email message body.</param>
        Task SendEmailAsync(string to, string subject, string body);
    }
}
