using System;
using System.ComponentModel.DataAnnotations;
using CareerMate.Models;

namespace CareerMate.Models.DTOs
{
    public class ApplicationCreateDto
    {
        [Required]
        public int JobPostId { get; set; }

        [Url]
        public string? CvUrl { get; set; }
    }

    public class ApplicationDto
    {
        public int Id { get; set; }
        public int JobPostId { get; set; }
        public string JobTitle { get; set; } = "";
        public string? CompanyName { get; set; }
        public ApplicationStatus Status { get; set; }
        public DateTime AppliedAt { get; set; }
        public string? CvUrl { get; set; }
    }
}
