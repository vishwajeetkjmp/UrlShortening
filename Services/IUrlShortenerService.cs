using UrlShortenerApi.Models;

namespace UrlShortenerApi.Services
{
    public interface IUrlShortenerService
    {
        Task<UrlMapping> ShortenAsync(string originalUrl);
        Task<UrlMapping?> GetByCodeAsync(string code);
        Task<List<UrlMapping>> GetAllAsync();
        Task<List<UrlMapping>> SearchAsync(string keyword);
    }
}
