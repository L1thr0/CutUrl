using CutURL.Models;

namespace CutURL.Interfaces
{
    public interface IUrlService
    {
        Task<IEnumerable<Url>> GetAllAsync();
        Task<Url?> GetByIdAsync(long id);

        Task<Url?> GetByLongUrlAsync(string longUrl);

        Task<Url?> GetByShortUrlAsync(string shortUrl);

        Task<bool> CreateShortUrlAsync(string longUrl);
        Task UpdateAsync(long id, string newLongUrl);

        Task DeleteAsync(long id);

        Task RegisterClickAsync(string shortUrl);
    }
}