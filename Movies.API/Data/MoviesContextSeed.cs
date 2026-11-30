using Microsoft.EntityFrameworkCore;
using Movies.API.Model;

namespace Movies.API.Data;

public static class MoviesContextSeed
{
    public static async Task SeedAsync(MoviesAPIContext context)
    {
        await context.Database.EnsureCreatedAsync();

        if (await context.Movie.AnyAsync())
        {
            return;
        }

        var movies = new[]
        {
            new Movie { Id = 1, Title = "The Shawshank Redemption", Genre = "Drama", ReleaseDate = new DateTime(1994, 9, 23), ImageUrl = "https://image.tmdb.org/t/p/w500/q6y0Go1tsGEsmtFryDOJo3dEmqu.jpg", Owner = "Warner Bros." },
            new Movie { Id = 2, Title = "The Godfather", Genre = "Crime, Drama", ReleaseDate = new DateTime(1972, 3, 24), ImageUrl = "https://image.tmdb.org/t/p/w500/3bhkrj58Vtu7enYsRolD1fZdja1.jpg", Owner = "Paramount Pictures" },
            new Movie { Id = 3, Title = "The Dark Knight", Genre = "Action, Crime, Drama", ReleaseDate = new DateTime(2008, 7, 18), ImageUrl = "https://image.tmdb.org/t/p/w500/qJ2tW6WMUDux911r6m7haRef0WH.jpg", Owner = "Warner Bros." },
            new Movie { Id = 4, Title = "Pulp Fiction", Genre = "Crime, Drama", ReleaseDate = new DateTime(1994, 10, 14), ImageUrl = "https://image.tmdb.org/t/p/w500/d5iIlFn5s0ImszYzBPb8JPIfbXD.jpg", Owner = "Miramax Films" },
            new Movie { Id = 5, Title = "Forrest Gump", Genre = "Drama, Romance", ReleaseDate = new DateTime(1994, 7, 6), ImageUrl = "https://image.tmdb.org/t/p/w500/saHP97rTPS5eLmrLQEcANmKrsFl.jpg", Owner = "Paramount Pictures" },
            new Movie { Id = 6, Title = "Inception", Genre = "Action, Science Fiction", ReleaseDate = new DateTime(2010, 7, 16), ImageUrl = "https://image.tmdb.org/t/p/w500/9gk7adHYeDvHkCSEqAvQNLV5Uge.jpg", Owner = "Warner Bros." },
            new Movie { Id = 7, Title = "The Matrix", Genre = "Action, Science Fiction", ReleaseDate = new DateTime(1999, 3, 31), ImageUrl = "https://image.tmdb.org/t/p/w500/f89U3ADr1oiB1s9GkdPOEpXUk5H.jpg", Owner = "Warner Bros." },
            new Movie { Id = 8, Title = "Interstellar", Genre = "Adventure, Drama, Science Fiction", ReleaseDate = new DateTime(2014, 11, 7), ImageUrl = "https://image.tmdb.org/t/p/w500/gEU2QniE6E77NI6lCU6MxlNBvIx.jpg", Owner = "Paramount Pictures" },
            new Movie { Id = 9, Title = "Gladiator", Genre = "Action, Adventure, Drama", ReleaseDate = new DateTime(2000, 5, 5), ImageUrl = "https://image.tmdb.org/t/p/w500/ty8TGRuvJLPUmAR1H1nRIsgwvim.jpg", Owner = "DreamWorks Pictures" },
            new Movie { Id = 10, Title = "The Lord of the Rings: The Fellowship of the Ring", Genre = "Adventure, Fantasy", ReleaseDate = new DateTime(2001, 12, 19), ImageUrl = "https://image.tmdb.org/t/p/w500/6oom5QYQ2yQTMJIbnvbkBL9cHo6.jpg", Owner = "New Line Cinema" }
        };

        await context.Movie.AddRangeAsync(movies);
        await context.SaveChangesAsync();
    }
}
