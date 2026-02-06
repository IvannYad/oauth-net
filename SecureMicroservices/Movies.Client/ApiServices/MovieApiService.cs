using Movies.Client.Models;

namespace Movies.Client.ApiServices
{
    public class MovieApiService : IMovieApiService
    {
        public Task<Movie> CreateMovie(Movie movie)
        {
            throw new NotImplementedException();
        }

        public Task DeleteMovie(int id)
        {
            throw new NotImplementedException();
        }

        public Task<Movie> GetMovie(int id)
        {
            throw new NotImplementedException();
        }

        public Task<IEnumerable<Movie>> GetMovies()
        {
            return Task.FromResult<IEnumerable<Movie>>([
                new Movie(){ Id = 1, Genre = "asdas", Title = "Hello from the other side", Owner = "Tarantino", Rating = "Good", ReleaseDate = DateTime.Now, ImageUrl = "image" }
            ]);
        }

        public Task<Movie> UpdateMovie(Movie movie)
        {
            throw new NotImplementedException();
        }
    }
}
