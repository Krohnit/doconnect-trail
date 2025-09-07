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
    public class AnswerController : ControllerBase
    {
        private readonly DoConnectDbContext _context;
        private readonly IWebHostEnvironment _environment;
        private readonly INotificationService _notificationService;

        public AnswerController(DoConnectDbContext context, IWebHostEnvironment environment, INotificationService notificationService)
        {
            _context = context;
            _environment = environment;
            _notificationService = notificationService;
        }

        [HttpGet("question/{questionId}")]
        [AllowAnonymous]
        public async Task<ActionResult<IEnumerable<AnswerDto>>> GetAnswersByQuestion(int questionId)
        {
            var currentUserId = GetCurrentUserId();

            var answers = await _context.Answers
                .Include(a => a.User)
                .Include(a => a.Images)
                .Include(a => a.Likes)
                .Where(a => a.QuestionId == questionId && a.Status == "Approved")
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
                    ApprovedDate = a.ApprovedDate,
                    LikeCount = a.Likes.Count,
                    ImagePaths = a.Images.Select(img => img.FilePath).ToList(),
                    IsLikedByCurrentUser = currentUserId.HasValue &&
                                         a.Likes.Any(al => al.UserId == currentUserId.Value)
                })
                .ToListAsync();

            return Ok(answers);
        }

        [HttpPost]
        public async Task<ActionResult<AnswerDto>> CreateAnswer([FromForm] CreateAnswerDto createAnswerDto)
        {
            var userId = GetCurrentUserId();
            if (!userId.HasValue)
            {
                return Unauthorized();
            }

            // Check if question exists
            var question = await _context.Questions.FindAsync(createAnswerDto.QuestionId);
            if (question == null)
            {
                return NotFound("Question not found");
            }

            var answer = new Answer
            {
                QuestionId = createAnswerDto.QuestionId,
                UserId = userId.Value,
                Content = createAnswerDto.Content,
                Status = "Pending",
                CreatedDate = DateTime.UtcNow
            };

            _context.Answers.Add(answer);
            await _context.SaveChangesAsync();

            // Handle image uploads
            if (createAnswerDto.Images != null && createAnswerDto.Images.Any())
            {
                await SaveAnswerImages(answer.AnswerId, createAnswerDto.Images);
            }

            // Load the answer with user for notification
            await _context.Entry(answer).Reference(a => a.User).LoadAsync();

            // Send notification to admins
            await _notificationService.NotifyNewAnswerAsync(answer);

            // Return the created answer
            var createdAnswer = await GetAnswer(answer.AnswerId);
            return CreatedAtAction(nameof(GetAnswer), new { id = answer.AnswerId }, createdAnswer.Value);
        }

        [HttpGet("{id}")]
        [AllowAnonymous]
        public async Task<ActionResult<AnswerDto>> GetAnswer(int id)
        {
            var currentUserId = GetCurrentUserId();

            var answer = await _context.Answers
                .Include(a => a.User)
                .Include(a => a.Images)
                .Include(a => a.Likes)
                .FirstOrDefaultAsync(a => a.AnswerId == id);

            if (answer == null)
            {
                return NotFound();
            }

            var answerDto = new AnswerDto
            {
                AnswerId = answer.AnswerId,
                QuestionId = answer.QuestionId,
                UserId = answer.UserId,
                Username = answer.User.Username,
                Content = answer.Content,
                Status = answer.Status,
                CreatedDate = answer.CreatedDate,
                ApprovedDate = answer.ApprovedDate,
                LikeCount = answer.Likes.Count,
                ImagePaths = answer.Images.Select(img => img.FilePath).ToList(),
                IsLikedByCurrentUser = currentUserId.HasValue &&
                                     answer.Likes.Any(al => al.UserId == currentUserId.Value)
            };

            return Ok(answerDto);
        }

        [HttpPost("{id}/like")]
        public async Task<ActionResult> ToggleLike(int id)
        {
            var userId = GetCurrentUserId();
            if (!userId.HasValue)
            {
                return Unauthorized();
            }

            var answer = await _context.Answers.FindAsync(id);
            if (answer == null)
            {
                return NotFound();
            }

            var existingLike = await _context.AnswerLikes
                .FirstOrDefaultAsync(al => al.AnswerId == id && al.UserId == userId.Value);

            if (existingLike != null)
            {
                _context.AnswerLikes.Remove(existingLike);
            }
            else
            {
                var newLike = new AnswerLike
                {
                    AnswerId = id,
                    UserId = userId.Value,
                    LikedDate = DateTime.UtcNow
                };
                _context.AnswerLikes.Add(newLike);
            }

            await _context.SaveChangesAsync();
            return Ok();
        }

        private int? GetCurrentUserId()
        {
            var userIdClaim = User.FindFirst(ClaimTypes.NameIdentifier)?.Value;
            return int.TryParse(userIdClaim, out int userId) ? userId : null;
        }

        private async Task SaveAnswerImages(int answerId, List<IFormFile> images)
        {
            var uploadPath = Path.Combine(_environment.WebRootPath, "uploads");
            var allowedExtensions = new[] { ".jpg", ".jpeg", ".png", ".gif" };
            const long maxFileSize = 5 * 1024 * 1024; // 5MB

            foreach (var image in images)
            {
                if (FileUploadHelper.IsValidImageFile(image, allowedExtensions, maxFileSize))
                {
                    var imagePath = await FileUploadHelper.SaveFileAsync(image, uploadPath, "answers");

                    var answerImage = new AnswerImage
                    {
                        AnswerId = answerId,
                        FilePath = imagePath,
                        FileName = image.FileName,
                        FileExtension = Path.GetExtension(image.FileName),
                        FileSize = image.Length,
                        UploadedDate = DateTime.UtcNow
                    };

                    _context.AnswerImages.Add(answerImage);
                }
            }

            await _context.SaveChangesAsync();
        }
    }
}
