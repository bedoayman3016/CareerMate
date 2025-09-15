using System;
using System.ComponentModel.DataAnnotations;

namespace CareerMate.Models.DTOs
{
    public class NoteCreateDto
    {
        [Required] public string UserId { get; set; } = null!;
        public int? JobPostId { get; set; }
        public int? ApplicationId { get; set; }
        [Required, MaxLength(2000)] public string Content { get; set; } = string.Empty;
    }

    public class NoteDto
    {
        public int Id { get; set; }
        public string UserId { get; set; } = null!;
        public int? JobPostId { get; set; }
        public int? ApplicationId { get; set; }
        public string Content { get; set; } = string.Empty;
        public DateTime CreatedAt { get; set; }
    }
}
