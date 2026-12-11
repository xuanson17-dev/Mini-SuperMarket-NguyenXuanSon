using System.Net.Http.Headers;
using System.Net.Http.Json;
using System.Text.Json;

namespace MiniSupermarket.WinForms
{
    public static class SessionManager
    {
        public static string JwtToken { get; set; } = string.Empty;
        public static string CurrentRole { get; set; } = string.Empty;
    }

    public static class ApiClientService
    {
        private const string ApiUrl = "https://localhost:7055/api/";

        public static async Task<bool> LoginAsync(string username, string password)
        {
            using var client = new HttpClient { BaseAddress = new Uri(ApiUrl) };
            var response = await client.PostAsJsonAsync("auth/login", new
            {
                Username = username,
                Password = password
            });

            if (!response.IsSuccessStatusCode)
            {
                return false;
            }

            using var document = JsonDocument.Parse(await response.Content.ReadAsStringAsync());
            SessionManager.JwtToken = document.RootElement.GetProperty("token").GetString() ?? string.Empty;
            SessionManager.CurrentRole = document.RootElement.GetProperty("role").GetString() ?? string.Empty;
            return true;
        }

        public static HttpClient CreateAuthenticatedClient()
        {
            var client = new HttpClient { BaseAddress = new Uri(ApiUrl) };
            if (!string.IsNullOrWhiteSpace(SessionManager.JwtToken))
            {
                client.DefaultRequestHeaders.Authorization =
                    new AuthenticationHeaderValue("Bearer", SessionManager.JwtToken);
            }

            return client;
        }
    }
}
