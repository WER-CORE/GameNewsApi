using GameNewsApi.Data;
using GameNewsApi.DTO;
using GameNewsApi.Models;
using Microsoft.EntityFrameworkCore;

namespace GameNewsApi.Services
{
    public class NewsService : INewsService
    {
        private readonly AppDbContext _context;
        public NewsService(AppDbContext context)
        {
            _context = context;
        }

        public async Task<NewsItem> CreateNewsAsync(CreateNewsDto newsItem)
        {
            var _newsItem = new NewsItem
            {
                Date = DateTime.UtcNow,
                Category = newsItem.Category,
                Description = newsItem.Description,
                Title = newsItem.Title,
                ImageUrl = newsItem.ImageUrl,
            };

            _context.News.Add(_newsItem);
            await _context.SaveChangesAsync();

            return _newsItem;
        }

        public async Task<bool> UpdateNewsAsync(int id, UpdateNewsDto updateNewsDto)
        {
            var news = await _context.News.FindAsync(id);

            if (news == null)
                return false;

            news.Category = string.IsNullOrWhiteSpace(updateNewsDto.Category) 
                ? news.Category
                : updateNewsDto.Category;

            news.Description = string.IsNullOrWhiteSpace(updateNewsDto.Description)
                ? news.Description
                : updateNewsDto.Description;

            news.Title = string.IsNullOrWhiteSpace(updateNewsDto.Title)
                ? news.Title
                : updateNewsDto.Title;

            news.ImageUrl = string.IsNullOrWhiteSpace(updateNewsDto.ImageUrl)
                ? news.ImageUrl
                : updateNewsDto.ImageUrl;

            await _context.SaveChangesAsync();
            return true;
        }
        
        public async Task<bool> DeleteNewsAsync(int id)
        {
            var news = await _context.News.FindAsync(id);

            if (news == null)
                return false;

            _context.News.Remove(news);
            await _context.SaveChangesAsync();
            
            return true;
        }

        public async Task<List<NewsItem>> GetNewsAsync(string? category, int pageSize = 3, int page = 1)
        {
            int skip = (page - 1) * pageSize;

            if (!string.IsNullOrWhiteSpace(category))
            {
                var filteredNews = await _context.News.
                    Where(n => n.Category.ToLower() == category.ToLower()).
                    OrderByDescending(n => n.Date)
                    .Skip(skip)
                    .Take(pageSize).ToListAsync();
                return filteredNews;
            }
            else
            {
                var newsAll = await _context.News.OrderByDescending(n => n.Date).
                    Skip(skip)
                    .Take(pageSize).ToListAsync();
                return newsAll;
            }
        }
    }
}
