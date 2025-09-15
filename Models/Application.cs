using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;

namespace CareerMate.Models
{
    // حالة التقديم
    public enum ApplicationStatus
    {
        Applied = 0,   // تم التقديم
        HR = 1,
        Tech = 2,
        Offer = 3,
        Rejected = 4,
        Withdrawn = 5
    }

    public class Application
    {
        public int Id { get; set; }

        // ----- Relations -----
        [Required]
        public string UserId { get; set; } = null!;
        public ApplicationUser User { get; set; } = null!;

        [Required]
        public int JobPostId { get; set; }
        public JobPost JobPost { get; set; } = null!;

        // ----- Data -----
        public ApplicationStatus Status { get; set; } = ApplicationStatus.Applied;

        public DateTime AppliedAt { get; set; } = DateTime.UtcNow;
        public DateTime LastStatusChangedAt { get; set; } = DateTime.UtcNow;

        [MaxLength(400)]
        public string? CvUrl { get; set; }

        // ----- Navigation -----
        public ICollection<Interview> Interviews { get; set; } = new List<Interview>();
        public ICollection<ApplicationStatusChange> StatusChanges { get; set; } = new List<ApplicationStatusChange>();
        public ICollection<Note> Notes { get; set; } = new List<Note>();
    }
}
