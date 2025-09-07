using DoConnect.Data;
using DoConnect.DTOs;
using DoConnect.Helpers;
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
    [Authorize]
    public class QuestionController : ControllerBase
    {
        private readonly DoConnectDbContext _context;
        private readonly IWebHostEnvironment _environment;
        private readonly INotificationService _notificationService;

        public QuestionController(DoConnectDbContext context, IWebHostEnvironment environment, INotificationService notificationService)
        {
            _context = context;
            _environment = environment;
            _notificationService = notificationService;
        }

        [HttpGet]
        [AllowAnonymous]
        public async Task<ActionResult<IEnumerable<QuestionDto>>> GetQuestions(
            [FromQuery] string? topic = null,
            [FromQuery] string? search = null,
            [FromQuery] int page = 1,
            [FromQuery] int pageSize = 10)
        {
            var query = _context.Questions
                .Include(q => q.User)
                .Include(q => q.Images)
                .Include(q => q.Answers)
                .Include(q => q.Likes)
                .Where(q => q.Status == "Approved")
                .AsQueryable();

            // Filter by topic
            if (!string.IsNullOrEmpty(topic))
            {
                query = query.Where(q => q.Topic!.ToLower().Contains(topic.ToLower()));
            }

            // Search in title and content
            if (!string.IsNullOrEmpty(search))
            {
                query = query.Where(q => q.Title.ToLower().Contains(search.ToLower()) ||
                                        q.Content.ToLower().Contains(search.ToLower()));
            }

            // Get current user ID for like status
            var currentUserId = GetCurrentUserId();

            var questions = await query
                .OrderByDescending(q => q.CreatedDate)
                .Skip((page - 1) * pageSize)
                .Take(pageSize)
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
                    ApprovedDate = q.ApprovedDate,
                    ViewCount = q.ViewCount,
                    LikeCount = q.Likes.Count,
                    AnswerCount = q.Answers.Count(a => a.Status == "Approved"),
                    ImagePaths = q.Images.Select(img => img.FilePath).ToList(),
                    IsLikedByCurrentUser = currentUserId.HasValue &&
                                         q.Likes.Any(ql => ql.UserId == currentUserId.Value)
                })
                .ToListAsync();

            return Ok(questions);
        }

        [HttpGet("{id}")]
        [AllowAnonymous]
        public async Task<ActionResult<QuestionDto>> GetQuestion(int id)
        {
            var question = await _context.Questions
                .Include(q => q.User)
                .Include(q => q.Images)
                .Include(q => q.Answers)
                    .ThenInclude(a => a.User)
                .Include(q => q.Answers)
                    .ThenInclude(a => a.Images)
                .Include(q => q.Likes)
                .FirstOrDefaultAsync(q => q.QuestionId == id);

            if (question == null)
            {
                return NotFound();
            }

            // Increment view count
            question.ViewCount++;
            await _context.SaveChangesAsync();

            var currentUserId = GetCurrentUserId();

            var questionDto = new QuestionDto
            {
                QuestionId = question.QuestionId,
                UserId = question.UserId,
                Username = question.User.Username,
                Title = question.Title,
                Content = question.Content,
                Topic = question.Topic,
                Status = question.Status,
                CreatedDate = question.CreatedDate,
                ApprovedDate = question.ApprovedDate,
                ViewCount = question.ViewCount,
                LikeCount = question.Likes.Count,
                AnswerCount = question.Answers.Count(a => a.Status == "Approved"),
                ImagePaths = question.Images.Select(img => img.FilePath).ToList(),
                IsLikedByCurrentUser = currentUserId.HasValue &&
                                     question.Likes.Any(ql => ql.UserId == currentUserId.Value)
            };

            return Ok(questionDto);
        }

        [HttpPost]
        public async Task<ActionResult<QuestionDto>> CreateQuestion([FromForm] CreateQuestionDto createQuestionDto)
        {
            var userId = GetCurrentUserId();
            if (!userId.HasValue)
            {
                return Unauthorized();
            }

            var question = new Question
            {
                UserId = userId.Value,
                Title = createQuestionDto.Title,
                Content = createQuestionDto.Content,
                Topic = createQuestionDto.Topic,
                Status = "Pending",
                CreatedDate = DateTime.UtcNow,
                ViewCount = 0
            };

            _context.Questions.Add(question);
            await _context.SaveChangesAsync();

            // Handle image uploads
            if (createQuestionDto.Images != null && createQuestionDto.Images.Any())
            {
                await SaveQuestionImages(question.QuestionId, createQuestionDto.Images);
            }

            // Load the question with user for notification
            await _context.Entry(question).Reference(q => q.User).LoadAsync();

            // Send notification to admins
            await _notificationService.NotifyNewQuestionAsync(question);

            // Return the created question
            var createdQuestion = await GetQuestion(question.QuestionId);
            return CreatedAtAction(nameof(GetQuestion), new { id = question.QuestionId }, createdQuestion.Value);
        }

        private int? GetCurrentUserId()
        {
            var userIdClaim = User.FindFirst(ClaimTypes.NameIdentifier)?.Value;
            return int.TryParse(userIdClaim, out int userId) ? userId : null;
        }

        private async Task SaveQuestionImages(int questionId, List<IFormFile> images)
        {
            var uploadPath = Path.Combine(_environment.WebRootPath, "uploads");
            var allowedExtensions = new[] { ".jpg", ".jpeg", ".png", ".gif" };
            const long maxFileSize = 5 * 1024 * 1024; // 5MB

            foreach (var image in images)
            {
                if (FileUploadHelper.IsValidImageFile(image, allowedExtensions, maxFileSize))
                {
                    var imagePath = await FileUploadHelper.SaveFileAsync(image, uploadPath, "questions");

                    var questionImage = new QuestionImage
                    {
                        QuestionId = questionId,
                        FilePath = imagePath,
                        FileName = image.FileName,
                        FileExtension = Path.GetExtension(image.FileName),
                        FileSize = image.Length,
                        UploadedDate = DateTime.UtcNow
                    };

                    _context.QuestionImages.Add(questionImage);
                }
            }

            await _context.SaveChangesAsync();
        }

        [HttpPost("{id}/like")]
        public async Task<ActionResult> ToggleLike(int id)
        {
            var userId = GetCurrentUserId();
            if (!userId.HasValue)
            {
                return Unauthorized();
            }

            var question = await _context.Questions.FindAsync(id);
            if (question == null)
            {
                return NotFound();
            }

            var existingLike = await _context.QuestionLikes
                .FirstOrDefaultAsync(ql => ql.QuestionId == id && ql.UserId == userId.Value);

            if (existingLike != null)
            {
                _context.QuestionLikes.Remove(existingLike);
            }
            else
            {
                var newLike = new QuestionLike
                {
                    QuestionId = id,
                    UserId = userId.Value,
                    LikedDate = DateTime.UtcNow
                };
                _context.QuestionLikes.Add(newLike);
            }

            await _context.SaveChangesAsync();
            return Ok();
        }
    }
}
