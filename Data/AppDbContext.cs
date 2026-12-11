using GameNewsApi.Models;
using Microsoft.EntityFrameworkCore;

namespace GameNewsApi.Data
{
    public class AppDbContext : DbContext
    {
        public AppDbContext(DbContextOptions<AppDbContext> options) : base(options) { }

        public DbSet<NewsItem> News { get; set; } 
    }
}
