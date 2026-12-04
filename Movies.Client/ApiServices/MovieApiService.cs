using Duende.IdentityModel.Client;
using Microsoft.AspNetCore.Authentication;
using Microsoft.IdentityModel.Protocols.OpenIdConnect;
using Movies.Client.Models;
using System.Net.Http.Json;

namespace Movies.Client.ApiServices
{
    public class MovieApiService : IMovieApiService
    {
        private readonly IHttpClientFactory _httpClientFactory;
        private readonly IHttpContextAccessor _httpContextAccessor;
        public MovieApiService(IHttpClientFactory httpClientFactory, IHttpContextAccessor httpContextAccessor)
        {
            _httpClientFactory = httpClientFactory ?? throw new ArgumentNullException(nameof(httpClientFactory));
            _httpContextAccessor = httpContextAccessor;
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

        public async Task<UserInfoViewModel> GetUserInfo()
        {
            var httpContext = _httpContextAccessor.HttpContext
                ?? throw new InvalidOperationException("No active HTTP context is available.");

            var idpClient = _httpClientFactory.CreateClient("IDPClient");
            var metaDataResponse = await idpClient.GetDiscoveryDocumentAsync();
            if (metaDataResponse.IsError)
            {
                throw new HttpRequestException(
                    $"Unable to load the identity provider metadata: {metaDataResponse.Error}");
            }

            var accessToken = await httpContext.GetTokenAsync(
                OpenIdConnectParameterNames.AccessToken);

            if (string.IsNullOrWhiteSpace(accessToken))
            {
                throw new InvalidOperationException(
                    "No access token was found in the authenticated session.");
            }

            var userInfoResponse = await idpClient.GetUserInfoAsync(
                new UserInfoRequest
                {
                    Address = metaDataResponse.UserInfoEndpoint,
                    Token = accessToken
                });

            if (userInfoResponse.IsError)
            {
                throw new HttpRequestException(
                    $"Unable to retrieve user information: {userInfoResponse.Error}");
            }

            var userInfoDictionary = userInfoResponse.Claims
                .GroupBy(claim => claim.Type)
                .ToDictionary(
                    group => group.Key,
                    group => string.Join(", ", group.Select(claim => claim.Value)));

            return new UserInfoViewModel(userInfoDictionary);
        }
    }
}
