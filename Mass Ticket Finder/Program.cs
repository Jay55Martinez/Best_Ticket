using Mass_Ticket_Finder.Domain.Models;
using Mass_Ticket_Finder.Infra;
using Mass_Ticket_Finder.Application;

Console.WriteLine("Running Program");
HttpClient client = new HttpClient();
HttpsGetTickets request = new HttpsGetTickets(client);
List<Game> games = await request.GetGames();
TicketAnalyzer analyzer = new TicketAnalyzer();


double bestTicketOdds = 0;
string bestGameName = "";
foreach (Game game in games)
{
    double ticketOdds = analyzer.CalculateWinningChance(game);
    if (ticketOdds > bestTicketOdds)
    {
        bestTicketOdds = ticketOdds;
        bestGameName = game.MassGameId + " " + game.GameName;
    }
}

Console.WriteLine($"Best Ticket Odds: {bestTicketOdds} for {bestGameName}");
Console.WriteLine("Program Finished");