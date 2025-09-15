using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;

namespace CareerMate.Models
{
    public enum EmploymentType
    {
        FullTime = 0,
        PartTime = 1,
        Internship = 2,
        Contract = 3
    }

    public enum WorkMode
    {
        Onsite = 0,
        Remote = 1,
        Hybrid = 2
    }

    public class JobPost
    {
        public int Id { get; set; }

        [Required, MaxLength(200)]
        public string Title { get; set; } = string.Empty;

        public string? Description { get; set; }

        [MaxLength(120)]
        public string? Location { get; set; }

        public EmploymentType EmploymentType { get; set; } = EmploymentType.FullTime;
        public WorkMode WorkMode { get; set; } = WorkMode.Onsite;

        public DateTime PostedAt { get; set; } = DateTime.UtcNow;

        // Relations
        public int CompanyId { get; set; }
        public Company Company { get; set; } = null!;

        public ICollection<Application> Applications { get; set; } = new List<Application>();
        public ICollection<Note> Notes { get; set; } = new List<Note>();
    }
}
