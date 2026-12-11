using GameNewsApi.DTO;
using GameNewsApi.Models;

namespace GameNewsApi.Services
{
    public interface INewsService
    {
        Task<List<NewsItem>> GetNewsAsync(string? category, int pageSize = 3, int page = 1);
        Task<NewsItem> CreateNewsAsync(CreateNewsDto newsItem);
        Task<bool> DeleteNewsAsync(int id);
        Task<bool> UpdateNewsAsync(int id, UpdateNewsDto updateNews);
    }
}
