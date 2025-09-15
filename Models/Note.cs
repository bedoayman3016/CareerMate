using System.ComponentModel.DataAnnotations;

namespace CareerMate.Models
{
    // ===== Entity =====
    public class Note
    {
        public int Id { get; set; } // Primary Key

        // FK -> User (the note owner)
        [Required]
        public string UserId { get; set; } = null!;
        public ApplicationUser User { get; set; } = null!;

        // Optional: note can be attached to a JobPost
        public int? JobPostId { get; set; }
        public JobPost? JobPost { get; set; }

        // Optional: note can be attached to an Application
        public int? ApplicationId { get; set; }
        public Application? Application { get; set; }

        [Required, MaxLength(4000)]
        public string Content { get; set; } = string.Empty;
        // The actual text of the note

        public DateTime CreatedAt { get; set; } = DateTime.UtcNow;
        // When the note was created
    }
}
