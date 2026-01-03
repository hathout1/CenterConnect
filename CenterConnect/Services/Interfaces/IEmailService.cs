using CenterConnect.Models.Entities;

namespace CenterConnect.Services.Interfaces
{
    public interface IEmailService
    {
        Task<bool> SendEmailAsync(string to, string subject, string body);
        Task<bool> SendMeetingConfirmationAsync(Meeting meeting);
    }
}
