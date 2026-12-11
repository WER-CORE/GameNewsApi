using GameNewsApi.Data;
using GameNewsApi.DTO;
using GameNewsApi.Models;
using GameNewsApi.Services;
using Microsoft.AspNetCore.Hosting.Server;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.Formatters;
using Microsoft.AspNetCore.RateLimiting;
using Microsoft.EntityFrameworkCore;

namespace GameNewsApi.Controllers
{
    [ApiController]
    [Route("api/[controller]")]
    public class NewsController : ControllerBase
    {
        private readonly INewsService _newsService;
        private readonly IConfiguration _configuration;

        public NewsController(IConfiguration configuration, INewsService newsService)
        {
            _configuration = configuration;
            _newsService = newsService;
        }

        [EnableRateLimiting("fixed")]
        [HttpGet]
        public async Task<IActionResult> GetNews([FromQuery] string? category, int pageSize = 3, int page = 1)
        {
            if (pageSize < 1 || page < 1 || pageSize > 20)
                return BadRequest();

            var news = await _newsService.GetNewsAsync(category, pageSize, page);
            return Ok(news);
        }

        [HttpPost]
        public async Task<IActionResult> CreateNews([FromBody] CreateNewsDto newsItem, [FromHeader(Name = "X-Api-Key")] string? apiKey)
        {
            bool isBot = IsApiKeyValid(apiKey);

            if (!isBot)
                return Unauthorized();

            var _newsitem = await _newsService.CreateNewsAsync(newsItem);

            return Ok(_newsitem);
        }

        [HttpDelete("{id}")]
        public async Task<IActionResult> DeleteNews(int id, [FromHeader(Name = "X-Api-Key")] string? apiKey)
        {
            bool isBot = IsApiKeyValid(apiKey);

            if (!isBot)
                return Unauthorized();

            bool isSucced = await _newsService.DeleteNewsAsync(id);

            if (isSucced)
                return NoContent();
            else
                return NotFound();
        }

        [HttpPut("{id}")]
        public async Task<IActionResult> UpdateNews(int id, [FromHeader(Name = "X-Api-Key")] string? apiKey, [FromBody] UpdateNewsDto updateNews)
        {
            bool isBot = IsApiKeyValid(apiKey);

            if (!isBot)
                return Unauthorized();

            bool isSucced = await _newsService.UpdateNewsAsync(id, updateNews);

            if (isSucced)
                return Ok();
            else
                return NotFound();
        }

        private bool IsApiKeyValid(string? apiKey)
        {
            var expectedKey = _configuration["ApiKey"];

            if (string.IsNullOrEmpty(expectedKey) || apiKey != expectedKey)
                return false;

            return true;
        }
    }
}
