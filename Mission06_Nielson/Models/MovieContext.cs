using Microsoft.EntityFrameworkCore;

namespace Mission06_Nielson.Models
{
    public class MovieContext : DbContext
    {
        public MovieContext(DbContextOptions<MovieContext> options) : base(options)
        {
        }

        public DbSet<Movie> MovieCollection { get; set; }
        public DbSet<Category> Categories { get; set; }

        /// <summary>
        /// Maps to the "Movies" table (BYU database uses this name, not "MovieCollection").
        /// </summary>
        protected override void OnModelCreating(ModelBuilder modelBuilder)
        {
            modelBuilder.Entity<Movie>().ToTable("Movies");
        }
    }
}
