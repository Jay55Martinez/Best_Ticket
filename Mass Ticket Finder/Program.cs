using Mass_Ticket_Finder.Domain.Models;
using Mass_Ticket_Finder.Infra;

Console.WriteLine("Running Program");
HttpClient client = new HttpClient();
HttpsGetTickets request = new HttpsGetTickets(client);
List<Game> games = await request.GetGames();
foreach (Game game in games)
{
    Console.WriteLine(game.GameName);
}
Console.WriteLine("Program Finished");