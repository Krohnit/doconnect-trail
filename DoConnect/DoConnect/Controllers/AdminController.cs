using DoConnect.Data;
using DoConnect.DTOs;
using DoConnect.Models;
using DoConnect.Services;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using System.Security.Claims;

namespace DoConnect.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    [Authorize(Roles = "Admin")]
    public class AdminController : ControllerBase
    {
        private readonly DoConnectDbContext _context;
        private readonly INotificationService _notificationService;

        public AdminController(DoConnectDbContext context, INotificationService notificationService)
        {
            _context = context;
            _notificationService = notificationService;
        }

        [HttpGet("pending-questions")]
        public async Task<ActionResult<IEnumerable<QuestionDto>>> GetPendingQuestions()
        {
            var questions = await _context.Questions
                .Include(q => q.User)
                .Include(q => q.Images)
                .Include(q => q.Answers)
                .Include(q => q.Likes)
                .Where(q => q.Status == "Pending")
                .OrderByDescending(q => q.CreatedDate)
                .Select(q => new QuestionDto
                {
                    QuestionId = q.QuestionId,
                    UserId = q.UserId,
                    Username = q.User.Username,
                    Title = q.Title,
                    Content = q.Content,
                    Topic = q.Topic,
                    Status = q.Status,
                    CreatedDate = q.CreatedDate,
                    ViewCount = q.ViewCount,
                    LikeCount = q.Likes.Count,
                    AnswerCount = q.Answers.Count,
                    ImagePaths = q.Images.Select(img => img.FilePath).ToList()
                })
                .ToListAsync();

            return Ok(questions);
        }

        [HttpGet("pending-answers")]
        public async Task<ActionResult<IEnumerable<AnswerDto>>> GetPendingAnswers()
        {
            var answers = await _context.Answers
                .Include(a => a.User)
                .Include(a => a.Images)
                .Include(a => a.Likes)
                .Include(a => a.Question)
                .Where(a => a.Status == "Pending")
                .OrderByDescending(a => a.CreatedDate)
                .Select(a => new AnswerDto
                {
                    AnswerId = a.AnswerId,
                    QuestionId = a.QuestionId,
                    UserId = a.UserId,
                    Username = a.User.Username,
                    Content = a.Content,
                    Status = a.Status,
                    CreatedDate = a.CreatedDate,
                    LikeCount = a.Likes.Count,
                    ImagePaths = a.Images.Select(img => img.FilePath).ToList(),
                    QuestionTitle = a.Question.Title
                })
                .ToListAsync();

            return Ok(answers);
        }

        [HttpPost("approve-question/{id}")]
        public async Task<ActionResult> ApproveQuestion(int id)
        {
            var question = await _context.Questions.FindAsync(id);
            if (question == null)
            {
                return NotFound();
            }

            var adminId = GetCurrentUserId();
            question.Status = "Approved";
            question.ApprovedDate = DateTime.UtcNow;
            question.ApprovedByUserId = adminId;

            await _context.SaveChangesAsync();

            // Load the question with user for notification
            await _context.Entry(question).Reference(q => q.User).LoadAsync();

            // Send notification to user
            await _notificationService.NotifyQuestionApprovedAsync(question);

            return Ok();
        }

        [HttpPost("reject-question/{id}")]
        public async Task<ActionResult> RejectQuestion(int id)
        {
            var question = await _context.Questions.FindAsync(id);
            if (question == null)
            {
                return NotFound();
            }

            var adminId = GetCurrentUserId();
            question.Status = "Rejected";
            question.ApprovedByUserId = adminId;

            await _context.SaveChangesAsync();
            return Ok();
        }

        [HttpPost("approve-answer/{id}")]
        public async Task<ActionResult> ApproveAnswer(int id)
        {
            var answer = await _context.Answers.FindAsync(id);
            if (answer == null)
            {
                return NotFound();
            }

            var adminId = GetCurrentUserId();
            answer.Status = "Approved";
            answer.ApprovedDate = DateTime.UtcNow;
            answer.ApprovedByUserId = adminId;

            await _context.SaveChangesAsync();

            // Load the answer with user for notification
            await _context.Entry(answer).Reference(a => a.User).LoadAsync();

            // Send notification to user
            await _notificationService.NotifyAnswerApprovedAsync(answer);

            return Ok();
        }

        [HttpPost("reject-answer/{id}")]
        public async Task<ActionResult> RejectAnswer(int id)
        {
            var answer = await _context.Answers.FindAsync(id);
            if (answer == null)
            {
                return NotFound();
            }

            var adminId = GetCurrentUserId();
            answer.Status = "Rejected";
            answer.ApprovedByUserId = adminId;

            await _context.SaveChangesAsync();
            return Ok();
        }

        [HttpGet("rejected-questions")]
        public async Task<ActionResult<IEnumerable<QuestionDto>>> GetRejectedQuestions()
        {
            var questions = await _context.Questions
                .Include(q => q.User)
                .Include(q => q.Images)
                .Include(q => q.Answers)
                .Include(q => q.Likes)
                .Where(q => q.Status == "Rejected")
                .OrderByDescending(q => q.CreatedDate)
                .Select(q => new QuestionDto
                {
                    QuestionId = q.QuestionId,
                    UserId = q.UserId,
                    Username = q.User.Username,
                    Title = q.Title,
                    Content = q.Content,
                    Topic = q.Topic,
                    Status = q.Status,
                    CreatedDate = q.CreatedDate,
                    ViewCount = q.ViewCount,
                    LikeCount = q.Likes.Count,
                    AnswerCount = q.Answers.Count,
                    ImagePaths = q.Images.Select(img => img.FilePath).ToList()
                })
                .ToListAsync();

            return Ok(questions);
        }

        [HttpGet("rejected-answers")]
        public async Task<ActionResult<IEnumerable<AnswerDto>>> GetRejectedAnswers()
        {
            var answers = await _context.Answers
                .Include(a => a.User)
                .Include(a => a.Images)
                .Include(a => a.Likes)
                .Include(a => a.Question)
                .Where(a => a.Status == "Rejected")
                .OrderByDescending(a => a.CreatedDate)
                .Select(a => new AnswerDto
                {
                    AnswerId = a.AnswerId,
                    QuestionId = a.QuestionId,
                    UserId = a.UserId,
                    Username = a.User.Username,
                    Content = a.Content,
                    Status = a.Status,
                    CreatedDate = a.CreatedDate,
                    LikeCount = a.Likes.Count,
                    ImagePaths = a.Images.Select(img => img.FilePath).ToList(),
                    QuestionTitle = a.Question.Title
                })
                .ToListAsync();

            return Ok(answers);
        }

        [HttpGet("dashboard-stats")]
        public async Task<ActionResult<object>> GetDashboardStats()
        {
            var stats = new
            {
                TotalQuestions = await _context.Questions.CountAsync(),
                PendingQuestions = await _context.Questions.CountAsync(q => q.Status == "Pending"),
                ApprovedQuestions = await _context.Questions.CountAsync(q => q.Status == "Approved"),
                RejectedQuestions = await _context.Questions.CountAsync(q => q.Status == "Rejected"),
                TotalAnswers = await _context.Answers.CountAsync(),
                PendingAnswers = await _context.Answers.CountAsync(a => a.Status == "Pending"),
                ApprovedAnswers = await _context.Answers.CountAsync(a => a.Status == "Approved"),
                RejectedAnswers = await _context.Answers.CountAsync(a => a.Status == "Rejected"),
                TotalUsers = await _context.Users.CountAsync(),
                ActiveUsers = await _context.Users.CountAsync(u => u.IsActive)
            };

            return Ok(stats);
        }

        private int? GetCurrentUserId()
        {
            var userIdClaim = User.FindFirst(ClaimTypes.NameIdentifier)?.Value;
            return int.TryParse(userIdClaim, out int userId) ? userId : null;
        }
    }
}
