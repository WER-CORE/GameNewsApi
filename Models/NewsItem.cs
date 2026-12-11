using System.ComponentModel.DataAnnotations;

namespace GameNewsApi.Models
{
    public class NewsItem
    {
        public int Id { get; set; }
        public string Category { get; set; } = string.Empty;
        public string Title { get; set; } = string.Empty;
        public string Description { get; set; } = string.Empty;
        public DateTime Date { get; set; } = DateTime.UtcNow;
        [Url]
        public string? ImageUrl { get; set; }
    }
}
