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
            
            var result = new List<Game>(games.Count);
            
            // Use the GameIds to get the game details
            foreach (var game in games)
            {
                result.Add(await GetGame(Convert.ToString(game.MassGameId), cancellationToken));
            }
            // result.Add(await GetGame(Convert.ToString(games[0].MassGameId), cancellationToken));

            return result;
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

    private async Task<Game> GetGame(string massGameId, CancellationToken cancellationToken = default)
    {
        try
        {
            using var response = await _client.GetAsync(Url + "?gameID=" + massGameId, cancellationToken);

            response.EnsureSuccessStatusCode();
            
            var jsonResponseBody = await response.Content.ReadAsStringAsync(cancellationToken);
            
            var options = new JsonSerializerOptions
            {
                PropertyNameCaseInsensitive = true
            };
            
            var game = JsonSerializer.Deserialize<Game>(jsonResponseBody, options);
            
            if (game is null)
                throw new InvalidOperationException("No games found from API response.");

            return game;
        }
        catch (TaskCanceledException)
        {
            Console.WriteLine("Request was canceled.");
            return new Game();
        }
        catch (HttpRequestException ex)
        {
            Console.WriteLine($"Network error while fetching games: {ex.Message}");
            return new Game();
        }
        catch (JsonException ex)
        {
            Console.WriteLine($"JSON parsing error: {ex.Message}");
            return new Game();
        }
    }
}