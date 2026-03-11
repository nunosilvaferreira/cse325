using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.DependencyInjection;
using MvcMovie.Models;

namespace MvcMovie.Data;

public static class SeedData
{
    public static void Initialize(IServiceProvider serviceProvider)
    {
        using var context = new MvcMovieContext(
            serviceProvider.GetRequiredService<DbContextOptions<MvcMovieContext>>());

        if (context.Movie.Any())
        {
            return;
        }

        context.Movie.AddRange(
            new Movie
            {
                Title = "The Matrix",
                ReleaseDate = new DateTime(1999, 3, 31),
                Genre = "Sci-Fi",
                Price = 9.99m,
                Rating = "R"
            },
            new Movie
            {
                Title = "Inception",
                ReleaseDate = new DateTime(2010, 7, 16),
                Genre = "Sci-Fi",
                Price = 10.99m,
                Rating = "PG-13"
            },
            new Movie
            {
                Title = "The Lord of the Rings: The Fellowship of the Ring",
                ReleaseDate = new DateTime(2001, 12, 19),
                Genre = "Fantasy",
                Price = 11.99m,
                Rating = "PG-13"
            },
            new Movie
            {
                Title = "When Harry Met Sally",
                ReleaseDate = new DateTime(1989, 7, 21),
                Genre = "Romantic Comedy",
                Price = 7.99m,
                Rating = "R"
            }
        );

        context.SaveChanges();
    }
}
