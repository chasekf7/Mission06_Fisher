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

            // Seed Category data (from spreadsheet categories)
            modelBuilder.Entity<Category>().HasData(
                new Category { CategoryId = 1, CategoryName = "Action/Adventure" },
                new Category { CategoryId = 2, CategoryName = "Comedy" },
                new Category { CategoryId = 3, CategoryName = "Drama" },
                new Category { CategoryId = 4, CategoryName = "Family" },
                new Category { CategoryId = 5, CategoryName = "Horror/Suspense" },
                new Category { CategoryId = 6, CategoryName = "Miscellaneous" },
                new Category { CategoryId = 7, CategoryName = "Television" },
                new Category { CategoryId = 8, CategoryName = "VHS" }
            );

            // Seed 3 favorite movies
            modelBuilder.Entity<Movie>().HasData(
                new Movie
                {
                    MovieId = 1,
                    Title = "Interstellar",
                    Year = "2014",
                    Director = "Christopher Nolan",
                    CategoryId = 1,
                    Rating = "PG-13",
                    Edited = false,
                    LentTo = null,
                    Notes = "Mind-blowing sci-fi"
                },
                new Movie
                {
                    MovieId = 2,
                    Title = "The Shawshank Redemption",
                    Year = "1994",
                    Director = "Frank Darabont",
                    CategoryId = 3,
                    Rating = "R",
                    Edited = false,
                    LentTo = null,
                    Notes = "All-time classic"
                },
                new Movie
                {
                    MovieId = 3,
                    Title = "The Princess Bride",
                    Year = "1987",
                    Director = "Rob Reiner",
                    CategoryId = 2,
                    Rating = "PG",
                    Edited = false,
                    LentTo = null,
                    Notes = "As you wish"
                }
            );
        }
    }
}
