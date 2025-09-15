using System;

namespace CareerMate.Models
{
    public class ApplicationStatusChange
    {
        public int Id { get; set; }

        public int ApplicationId { get; set; }
        public Application Application { get; set; } = null!;

        public ApplicationStatus OldStatus { get; set; }
        public ApplicationStatus NewStatus { get; set; }

        public DateTime ChangedAt { get; set; } = DateTime.UtcNow;

        public string? ChangedByUserId { get; set; }
        public ApplicationUser? ChangedByUser { get; set; }

        public string? Comment { get; set; }
    }
}
