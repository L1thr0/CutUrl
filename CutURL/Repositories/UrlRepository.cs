using CutURL.Data;
using CutURL.Interfaces;
using CutURL.Models;
using Microsoft.EntityFrameworkCore;

namespace CutURL.Repositories
{
    public class UrlRepository : IUrlRepository
    {
        private readonly AppDbContext _context;
        public UrlRepository(AppDbContext context)
        {
            _context = context;
        }
        public async Task CreateAsync(Url url)
        {
            await _context.Urls.AddAsync(url);
        }

        public async Task DeleteAsync(long id)
        {
            var url = await GetByIdAsync(id);
            if(url != null)
                _context.Urls.Remove(url);
        }

        public async Task<IEnumerable<Url>> GetAllAsync()
        {
            return await _context.Urls.OrderByDescending(x => x.CreationDate).ToListAsync();
        }

        public async Task<Url?> GetByIdAsync(long id)
        {
            return await _context.Urls.FirstOrDefaultAsync(u => u.Id == id);
        }

        public async Task<Url?> GetByLongUrlAsync(string longUrl)
        {
            return await _context.Urls.FirstOrDefaultAsync(u => u.LongUrl == longUrl);
        }

        public async Task<Url?> GetByShortUrlAsync(string shortUrl)
        {
            return await _context.Urls.FirstOrDefaultAsync(u => u.ShortUrl == shortUrl);
        }

        public async Task SaveAsync()
        {
            await _context.SaveChangesAsync();
        }

        public async Task UpdateAsync(Url url)
        {
            _context.Urls.Update(url);
            await Task.CompletedTask;
        }
    }
}
