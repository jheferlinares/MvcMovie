using System;
using System.Linq;
using MvcMovie.Models;

namespace MvcMovie.Data
{
    public static class DbInitializer
    {
        public static void Initialize(MvcMovieContext context)
        {
            context.Database.EnsureCreated();

            // Look for any movies.
            if (context.Movie.Any())
            {
                return;   // DB has been seeded
            }

            var movies = new Movie[]
            {
                new Movie
                {
                    Title = "The Shawshank Redemption",
                    ReleaseDate = DateTime.Parse("1994-10-14"),
                    Genre = "Drama",
                    Price = 9.99M,
                    Rating = "R"
                },
                new Movie
                {
                    Title = "The Godfather",
                    ReleaseDate = DateTime.Parse("1972-03-24"),
                    Genre = "Crime",
                    Price = 8.99M,
                    Rating = "R"
                },
                new Movie
                {
                    Title = "The Dark Knight",
                    ReleaseDate = DateTime.Parse("2008-07-18"),
                    Genre = "Action",
                    Price = 10.99M,
                    Rating = "PG-13"
                },
                new Movie
                {
                    Title = "Pulp Fiction",
                    ReleaseDate = DateTime.Parse("1994-10-14"),
                    Genre = "Crime",
                    Price = 7.99M,
                    Rating = "R"
                },
                new Movie
                {
                    Title = "Forrest Gump",
                    ReleaseDate = DateTime.Parse("1994-07-06"),
                    Genre = "Drama",
                    Price = 8.49M,
                    Rating = "PG-13"
                },
                new Movie
                {
                    Title = "Inception",
                    ReleaseDate = DateTime.Parse("2010-07-16"),
                    Genre = "Sci-Fi",
                    Price = 9.99M,
                    Rating = "PG-13"
                },
                new Movie
                {
                    Title = "The Matrix",
                    ReleaseDate = DateTime.Parse("1999-03-31"),
                    Genre = "Sci-Fi",
                    Price = 7.99M,
                    Rating = "R"
                },
                new Movie
                {
                    Title = "Goodfellas",
                    ReleaseDate = DateTime.Parse("1990-09-19"),
                    Genre = "Crime",
                    Price = 6.99M,
                    Rating = "R"
                }
            };

            foreach (Movie m in movies)
            {
                context.Movie.Add(m);
            }
            context.SaveChanges();
        }
    }
}