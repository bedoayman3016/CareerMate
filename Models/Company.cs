using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;

namespace CareerMate.Models
{
    public class Company
    {
        public int Id { get; set; }

        [Required, MaxLength(200)]
        public string Name { get; set; } = string.Empty;

        [MaxLength(400)] public string? Website { get; set; }
        [MaxLength(120)] public string? Industry { get; set; }
        [MaxLength(400)] public string? Location { get; set; }
        public string? Description { get; set; }

        public DateTime CreatedAt { get; set; } = DateTime.UtcNow;

        // ⬇️ خلي المالك اختياري
        public string? OwnerId { get; set; }
        public ApplicationUser? Owner { get; set; }

        public ICollection<JobPost> JobPosts { get; set; } = new List<JobPost>();
    }
}
