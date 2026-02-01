using Microsoft.EntityFrameworkCore;
using UrlShortenerApi.Data;
using UrlShortenerApi.Models;

namespace UrlShortenerApi.Services
{
    public class UrlShortenerService : IUrlShortenerService
    {
        private readonly AppDbContext _context;

        public UrlShortenerService(AppDbContext context)
        {
            _context = context;
        }

        public async Task<UrlMapping> ShortenAsync(string originalUrl)
        {
            var mapping = new UrlMapping
            {
                OriginalUrl = originalUrl,
                ShortCode = GenerateShortCode(),
                CreatedAt = DateTime.UtcNow
            };

            _context.UrlMappings.Add(mapping);
            await _context.SaveChangesAsync();

            return mapping;
        }

        public async Task<UrlMapping?> GetByCodeAsync(string code)
        {
            return await _context.UrlMappings
                .FirstOrDefaultAsync(x => x.ShortCode == code);
        }

        public async Task<List<UrlMapping>> GetAllAsync()
        {
            return await _context.UrlMappings.ToListAsync();
        }

        public async Task<List<UrlMapping>> SearchAsync(string keyword)
        {
            return await _context.UrlMappings
                .Where(x => x.OriginalUrl.Contains(keyword))
                .ToListAsync();
        }

        private string GenerateShortCode()
        {
            return Guid.NewGuid().ToString("N").Substring(0, 6);
        }
    }
}
