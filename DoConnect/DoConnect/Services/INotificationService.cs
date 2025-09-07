using DoConnect.Models;

namespace DoConnect.Services
{
    public interface INotificationService
    {
        Task NotifyNewQuestionAsync(Question question);
        Task NotifyNewAnswerAsync(Answer answer);
        Task NotifyQuestionApprovedAsync(Question question);
        Task NotifyAnswerApprovedAsync(Answer answer);
    }
}
