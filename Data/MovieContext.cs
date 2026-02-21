using Microsoft.EntityFrameworkCore;
using Mission06_Fisher.Models;

namespace Mission06_Fisher.Data
{
    public class MovieContext : DbContext
    {
        public MovieContext(DbContextOptions<MovieContext> options) : base(options)
        {
        }

        public DbSet<Movie> Movies { get; set; }
        public DbSet<Category> Categories { get; set; }

        protected override void OnModelCreating(ModelBuilder modelBuilder)
        {
            base.OnModelCreating(modelBuilder);

            // No seeding needed - using existing database with Joel Hilton's complete movie collection
        }
    }
}
