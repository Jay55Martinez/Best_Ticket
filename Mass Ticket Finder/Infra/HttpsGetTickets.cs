using System.Text.Json;
using Mass_Ticket_Finder.Domain.Interfaces;
using Mass_Ticket_Finder.Domain.Models;

namespace Mass_Ticket_Finder.Infra;

public class HttpsGetTickets : ILotteryDataProvider
{
    private readonly HttpClient _client;
    private const string Url = "https://www.masslottery.com/api/v1/instant-game-prizes";
    
    // Inject HttpClient (best practice)
    public HttpsGetTickets(HttpClient client)
    {
        _client = client ?? throw new ArgumentNullException(nameof(client));
    }

    public async Task<List<Game>> GetGames(CancellationToken cancellationToken = default)
    {
        try
        {
            using var response = await _client.GetAsync(Url, cancellationToken);

            response.EnsureSuccessStatusCode();

            var jsonResponseBody = await response.Content.ReadAsStringAsync(cancellationToken);

            var options = new JsonSerializerOptions
            {
                PropertyNameCaseInsensitive = true
            };

            var games = JsonSerializer.Deserialize<List<Game>>(jsonResponseBody, options);

            if (games is null || games.Count == 0)
                throw new InvalidOperationException("No games found from API response.");

            return games;
        }
        catch (TaskCanceledException)
        {
            Console.WriteLine("Request was canceled.");
            return new List<Game>();
        }
        catch (HttpRequestException ex)
        {
            Console.WriteLine($"Network error while fetching games: {ex.Message}");
            return new List<Game>();
        }
        catch (JsonException ex)
        {
            Console.WriteLine($"JSON parsing error: {ex.Message}");
            return new List<Game>();
        }
    }
}