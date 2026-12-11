using System.ComponentModel.DataAnnotations;

namespace GameNewsApi.DTO
{
    public class UpdateNewsDto
    {
        public string Category { get; set; } = string.Empty;
        public string Title { get; set; } = string.Empty;
        public string Description { get; set; } = string.Empty;
        [Url]
        public string? ImageUrl { get; set; }
    }
}
