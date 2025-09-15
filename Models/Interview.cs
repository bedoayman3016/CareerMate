using System;
using System.ComponentModel.DataAnnotations;

namespace CareerMate.Models
{
    public class Interview
    {
        public int Id { get; set; }

        [Required]
        public int ApplicationId { get; set; }
        public Application Application { get; set; } = null!;

        [Required]
        public DateTime ScheduledAt { get; set; }  // UTC

        [MaxLength(200)]
        public string? LocationOrLink { get; set; }

        [MaxLength(400)]
        public string? Notes { get; set; }

        public DateTime CreatedAt { get; set; } = DateTime.UtcNow;
    }
}
