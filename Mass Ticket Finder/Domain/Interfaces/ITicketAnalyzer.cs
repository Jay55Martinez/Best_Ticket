using Mass_Ticket_Finder.Domain.Models;

namespace Mass_Ticket_Finder.Domain.Interfaces;

/*
 * 
 */
public interface ITicketAnalyzer
{
    double CalculateWinningChance(Game game);
}