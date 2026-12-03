using Duende.IdentityModel.Client;
using Movies.Client.Models;
using System.Net.Http.Json;

namespace Movies.Client.ApiServices
{
    public class MovieApiService : IMovieApiService
    {
        private readonly IHttpClientFactory _httpClientFactory;
        public MovieApiService(IHttpClientFactory httpClientFactory)
        {
            _httpClientFactory = httpClientFactory ?? throw new ArgumentNullException(nameof(httpClientFactory));
        }
        public async Task<Movie> CreateMovie(Movie movie)
        {
            var httpClient = _httpClientFactory.CreateClient("MovieAPIClient");
            using var response = await httpClient.PostAsJsonAsync("api/movies", movie);
            response.EnsureSuccessStatusCode();

            return await response.Content.ReadFromJsonAsync<Movie>()
                ?? throw new InvalidOperationException("The Movies API returned an empty response after creating the movie.");
        }

        public async Task DeleteMovie(int id)
        {
            var httpClient = _httpClientFactory.CreateClient("MovieAPIClient");
            using var response = await httpClient.DeleteAsync($"api/movies/{id}");
            response.EnsureSuccessStatusCode();
        }

        public async Task<Movie?> GetMovie(int id)
        {
            var httpClient = _httpClientFactory.CreateClient("MovieAPIClient");
            using var response = await httpClient.GetAsync(
                $"api/movies/{id}",
                HttpCompletionOption.ResponseHeadersRead);

            if (response.StatusCode == System.Net.HttpStatusCode.NotFound)
            {
                return null;
            }

            response.EnsureSuccessStatusCode();
            return await response.Content.ReadFromJsonAsync<Movie>();
        }

        public async Task<IEnumerable<Movie>> GetMovies()
        {

            var httpClient = _httpClientFactory.CreateClient("MovieAPIClient");
            using var request = new HttpRequestMessage(HttpMethod.Get, "api/movies");
            using var response = await httpClient.SendAsync(
                request,
                HttpCompletionOption.ResponseHeadersRead);
            response.EnsureSuccessStatusCode();
            var movieList = await response.Content.ReadFromJsonAsync<List<Movie>>();
            return movieList ?? [];
        }

        public async Task<Movie> UpdateMovie(Movie movie)
        {
            var httpClient = _httpClientFactory.CreateClient("MovieAPIClient");
            using var response = await httpClient.PutAsJsonAsync($"api/movies/{movie.Id}", movie);
            response.EnsureSuccessStatusCode();

            return movie;
        }
    }
}
