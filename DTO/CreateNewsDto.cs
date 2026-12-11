using Microsoft.AspNetCore.Mvc;
using System.ComponentModel.DataAnnotations;

namespace GameNewsApi.DTO
{
    public class CreateNewsDto
    {
        [Required]
        public string Category { get; set; } = string.Empty;
        [Required]
        public string Title { get; set; } = string.Empty;
        [Required]
        public string Description { get; set; } = string.Empty;
        [Url]
        public string? ImageUrl { get; set; }
    }
}
