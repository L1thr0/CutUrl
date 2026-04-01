using CutURL.Models;
using Microsoft.EntityFrameworkCore;

namespace CutURL.Data
{
    public class AppDbContext : DbContext
    {
        public DbSet<Url> Urls { get; set; }
        public AppDbContext(DbContextOptions<AppDbContext> options)
        : base(options)
        {
        }

        protected override void OnModelCreating(ModelBuilder builder)
        {
            builder.Entity<Url>(entity =>
            {
                entity.HasKey(x => x.Id);

                entity.HasIndex(x => x.ShortUrl)
                    .IsUnique();

                entity.Property(x => x.LongUrl)
                    .HasMaxLength(2048);

                entity.Property(x => x.ShortUrl)
                    .HasMaxLength(10);
            });
        }
    }
}
