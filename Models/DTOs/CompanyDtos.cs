using System.ComponentModel.DataAnnotations;

namespace CareerMate.Models.DTOs
{
    public class CompanyUpsertDto
    {
        [Required, StringLength(200)]
        public string Name { get; set; } = string.Empty;

        [Url, StringLength(400)]
        public string? Website { get; set; }

        [StringLength(120)]
        public string? Industry { get; set; }

        [StringLength(400)]
        public string? Location { get; set; }

        public string? Description { get; set; }
    }
}
