using Mass_Ticket_Finder.Domain.Interfaces;
using Mass_Ticket_Finder.Domain.Models;

namespace Mass_Ticket_Finder.Application;

public class TicketAnalyzer : ITicketAnalyzer
{
    public double CalculateWinningChance(Game game)
    {
        string[] odds = game.Odds.Split(' ');
        double numerator = Convert.ToDouble(odds[0]);
        double denominator = Convert.ToDouble(odds[2]);
        
        return numerator / denominator;
    }
}