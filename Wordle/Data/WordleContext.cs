using Microsoft.EntityFrameworkCore;
using Wordle.Models;

namespace Wordle.Data
{
    public class WordleContext : DbContext
    {
        public WordleContext(DbContextOptions<WordleContext> options) : base(options)
        {
        }

        public DbSet<Word> Words { get; set; }

        protected override void OnModelCreating(ModelBuilder modelBuilder)
        {
            modelBuilder.Entity<Word>(entity =>
            {
                entity.HasKey(e => e.Id);
                entity.Property(e => e.Letters).IsRequired().HasMaxLength(100);
                entity.Property(e => e.Length).IsRequired();
                entity.Property(e => e.Created).IsRequired();
            });

            base.OnModelCreating(modelBuilder);
        }
    }
}