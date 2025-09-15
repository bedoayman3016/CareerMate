using System.ComponentModel.DataAnnotations;
using CareerMate.Models;

namespace CareerMate.Models.DTOs
{
    public class JobPostMiniDto
    {
        public int Id { get; set; }
        public string Title { get; set; } = "";
        public int CompanyId { get; set; }
        public string? CompanyName { get; set; }
    }

    public class JobPostCreateDto
    {
        [Required, MaxLength(200)]
        public string Title { get; set; } = string.Empty;

        public string? Description { get; set; }

        [MaxLength(120)]
        public string? Location { get; set; }

        [Required]
        public EmploymentType EmploymentType { get; set; } = EmploymentType.FullTime;

        [Required]
        public WorkMode WorkMode { get; set; } = WorkMode.Onsite;

        [Required]
        public int CompanyId { get; set; }
    }
}
