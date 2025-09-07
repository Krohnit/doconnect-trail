using DoConnect.Hubs;
using DoConnect.Models;
using Microsoft.AspNetCore.SignalR;

namespace DoConnect.Services
{
    public class NotificationService : INotificationService
    {
        private readonly IHubContext<NotificationHub> _hubContext;

        public NotificationService(IHubContext<NotificationHub> hubContext)
        {
            _hubContext = hubContext;
        }

        public async Task NotifyNewQuestionAsync(Question question)
        {
            var notification = new
            {
                Type = "NewQuestion",
                Message = $"New question posted: {question.Title}",
                QuestionId = question.QuestionId,
                Username = question.User?.Username,
                CreatedDate = question.CreatedDate,
                Topic = question.Topic
            };

            await _hubContext.Clients.Group("Admins").SendAsync("ReceiveNotification", notification);
        }

        public async Task NotifyNewAnswerAsync(Answer answer)
        {
            var notification = new
            {
                Type = "NewAnswer",
                Message = $"New answer posted for question ID: {answer.QuestionId}",
                AnswerId = answer.AnswerId,
                QuestionId = answer.QuestionId,
                Username = answer.User?.Username,
                CreatedDate = answer.CreatedDate
            };

            await _hubContext.Clients.Group("Admins").SendAsync("ReceiveNotification", notification);
        }

        public async Task NotifyQuestionApprovedAsync(Question question)
        {
            var notification = new
            {
                Type = "QuestionApproved",
                Message = $"Your question '{question.Title}' has been approved",
                QuestionId = question.QuestionId,
                Username = question.User?.Username
            };

            await _hubContext.Clients.User(question.UserId.ToString()).SendAsync("ReceiveNotification", notification);
        }

        public async Task NotifyAnswerApprovedAsync(Answer answer)
        {
            var notification = new
            {
                Type = "AnswerApproved",
                Message = $"Your answer has been approved",
                AnswerId = answer.AnswerId,
                QuestionId = answer.QuestionId,
                Username = answer.User?.Username
            };

            await _hubContext.Clients.User(answer.UserId.ToString()).SendAsync("ReceiveNotification", notification);
        }
    }
}
