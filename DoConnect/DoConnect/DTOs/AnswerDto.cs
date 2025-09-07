namespace DoConnect.DTOs
{
    public class AnswerDto
    {
        public int AnswerId { get; set; }
        public int QuestionId { get; set; }
        public int UserId { get; set; }
        public string Username { get; set; } = string.Empty;
        public string Content { get; set; } = string.Empty;
        public string Status { get; set; } = string.Empty;
        public DateTime CreatedDate { get; set; }
        public DateTime? ApprovedDate { get; set; }
        public int LikeCount { get; set; }
        public bool IsAccepted { get; set; }
        public List<string> ImagePaths { get; set; } = new List<string>();
        public bool IsLikedByCurrentUser { get; set; }
        public string? QuestionTitle { get; set; }
    }
}
