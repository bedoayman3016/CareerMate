using System;
using System.ComponentModel.DataAnnotations;

namespace CareerMate.Models.DTOs
{
    public class InterviewCreateDto
    {
        [Required] public int ApplicationId { get; set; }
        [Required] public DateTime ScheduledAt { get; set; } // UTC
        [MaxLength(200)] public string? LocationOrLink { get; set; }
        [MaxLength(400)] public string? Notes { get; set; }
    }

    public class InterviewDto
    {
        public int Id { get; set; }
        public int ApplicationId { get; set; }
        public DateTime ScheduledAt { get; set; }
        public string? LocationOrLink { get; set; }
        public string? Notes { get; set; }
    }
}
