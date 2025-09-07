using DoConnect.Data;
using DoConnect.DTOs;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;

namespace DoConnect.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class SearchController : ControllerBase
    {
        private readonly DoConnectDbContext _context;

        public SearchController(DoConnectDbContext context)
        {
            _context = context;
        }

        [HttpGet("questions")]
        public async Task<ActionResult<IEnumerable<QuestionDto>>> SearchQuestions(
            [FromQuery] string query,
            [FromQuery] string? topic = null,
            [FromQuery] int page = 1,
            [FromQuery] int pageSize = 10)
        {
            if (string.IsNullOrWhiteSpace(query))
            {
                return BadRequest("Search query is required");
            }

            var searchQuery = _context.Questions
                .Include(q => q.User)
                .Include(q => q.Images)
                .Include(q => q.Answers)
                .Include(q => q.Likes)
                .Where(q => q.Status == "Approved" &&
                           (q.Title.ToLower().Contains(query.ToLower()) ||
                            q.Content.ToLower().Contains(query.ToLower()) ||
                            q.Topic!.ToLower().Contains(query.ToLower())));

            // Filter by topic if provided
            if (!string.IsNullOrEmpty(topic))
            {
                searchQuery = searchQuery.Where(q => q.Topic!.ToLower().Contains(topic.ToLower()));
            }

            var questions = await searchQuery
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
                    ImagePaths = q.Images.Select(img => img.FilePath).ToList()
                })
                .ToListAsync();

            return Ok(questions);
        }

        [HttpGet("topics")]
        public async Task<ActionResult<IEnumerable<string>>> GetPopularTopics()
        {
            var topics = await _context.Questions
                .Where(q => q.Status == "Approved" && !string.IsNullOrEmpty(q.Topic))
                .GroupBy(q => q.Topic)
                .OrderByDescending(g => g.Count())
                .Take(10)
                .Select(g => g.Key!)
                .ToListAsync();

            return Ok(topics);
        }

        [HttpGet("suggestions")]
        public async Task<ActionResult<IEnumerable<string>>> GetSearchSuggestions([FromQuery] string query)
        {
            if (string.IsNullOrWhiteSpace(query) || query.Length < 2)
            {
                return Ok(new List<string>());
            }

            var suggestions = await _context.Questions
                .Where(q => q.Status == "Approved" &&
                           (q.Title.ToLower().Contains(query.ToLower()) ||
                            q.Topic!.ToLower().Contains(query.ToLower())))
                .Select(q => new { q.Title, q.Topic })
                .Take(10)
                .ToListAsync();

            var result = new List<string>();
            
            // Add title suggestions
            result.AddRange(suggestions
                .Where(s => s.Title.ToLower().Contains(query.ToLower()))
                .Select(s => s.Title)
                .Distinct()
                .Take(5));

            // Add topic suggestions
            result.AddRange(suggestions
                .Where(s => !string.IsNullOrEmpty(s.Topic) && s.Topic.ToLower().Contains(query.ToLower()))
                .Select(s => s.Topic!)
                .Distinct()
                .Take(5));

            return Ok(result.Distinct().Take(10));
        }
    }
}
