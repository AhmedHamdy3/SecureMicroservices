using Microsoft.EntityFrameworkCore;

public class MoviesAPIContext(DbContextOptions<MoviesAPIContext> options) : DbContext(options)
{
    public DbSet<Movies.API.Model.Movie> Movie { get; set; } = default!;
}
