using System.ComponentModel.DataAnnotations;

namespace DoConnect.Models
{
    public class Group
    {
        [Key]
        public int GroupId { get; set; }

        [Required]
        [StringLength(100)]
        public string GroupName { get; set; } = string.Empty;

        [StringLength(500)]
        public string? Description { get; set; }

        public DateTime CreatedDate { get; set; } = DateTime.UtcNow;

        public int CreatedByUserId { get; set; }

        public bool IsActive { get; set; } = true;

        // Navigation properties
        public virtual User CreatedByUser { get; set; } = null!;
        public virtual ICollection<UserGroup> UserGroups { get; set; } = new List<UserGroup>();
    }
}
