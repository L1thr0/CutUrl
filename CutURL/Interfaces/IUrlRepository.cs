using CutURL.Models;

namespace CutURL.Interfaces
{
    public interface IUrlRepository
    {
        Task<IEnumerable<Url>> GetAllAsync();
        Task<Url?> GetByIdAsync(long id);
        Task<Url?> GetByLongUrlAsync(string longUrl);
        Task<Url?> GetByShortUrlAsync(string shortUrl);
        Task CreateAsync(Url url);
        Task UpdateAsync(Url url);
        Task DeleteAsync(long id);
        Task SaveAsync();
    }
}
