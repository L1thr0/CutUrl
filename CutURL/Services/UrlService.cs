using CutURL.Interfaces;
using CutURL.Models;
using System.Security.Cryptography;
using System.Text;

namespace CutURL.Services
{
    public class UrlService : IUrlService
    {
        private readonly IUrlRepository _repository;
        public UrlService(IUrlRepository repository)
        {
            _repository = repository;
        }
        public async Task<bool> CreateShortUrlAsync(string longUrl)
        {
            if (string.IsNullOrWhiteSpace(longUrl))
                return false;

            var existing = await GetByLongUrlAsync(longUrl);
            if (existing != null)
                return true;

            string shortCode = await GenerateShortCode(longUrl);

            var url = new Url
            {
                LongUrl = longUrl,
                ShortUrl = shortCode,
                CreationDate = DateTime.Now,
                Clicks = 0
            };

            await _repository.CreateAsync(url);
            await _repository.SaveAsync();

            return true;
        }

        public async Task DeleteAsync(long id)
        {
            await _repository.DeleteAsync(id);
            await _repository.SaveAsync();
        }

        public async Task<IEnumerable<Url>> GetAllAsync()
        {
            return await _repository.GetAllAsync();
        }

        public async Task<Url?> GetByIdAsync(long id)
        {
            return await _repository.GetByIdAsync(id);
        }

        public async Task<Url?> GetByLongUrlAsync(string longUrl)
        {
            return await _repository.GetByLongUrlAsync(longUrl);
        }

        public async Task<Url?> GetByShortUrlAsync(string shortUrl)
        {
            return await _repository.GetByShortUrlAsync(shortUrl);
        }

        public async Task RegisterClickAsync(string shortUrl)
        {
            var url = await GetByShortUrlAsync(shortUrl);

            if (url == null) return;

            url.Clicks++;

            await _repository.UpdateAsync(url);
            await _repository.SaveAsync();
        }

        public async Task UpdateAsync(long id, string newLongUrl)
        {
            var url = await _repository.GetByIdAsync(id);

            if (url == null)
                return;

            if (url.LongUrl == newLongUrl)
                return;

            url.LongUrl = newLongUrl;

            await _repository.UpdateAsync(url);
            await _repository.SaveAsync();
        }

        private async Task<string> GenerateShortCode(string longUrl)
        {
            int salt = 0;

            while (true)
            {
                var input = longUrl + salt;

                using var sha = SHA256.Create();

                var hash = sha.ComputeHash(Encoding.UTF8.GetBytes(input));

                var code = HashToString(hash).Substring(0, 6);

                var exists = await _repository.GetByShortUrlAsync(code);

                if (exists == null)
                    return code;

                salt++;
            }
        }

        private string HashToString(byte[] hash)
        {
            const string chars = "abcdefghijklmnopqrstuvwxyzABCDEFGHIJKLMNOPQRSTUVWXYZ0123456789";

            var result = new StringBuilder();

            foreach (var h in hash)
                result.Append(chars[h % chars.Length]);

            return result.ToString();
        }

    }
}
