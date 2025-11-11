namespace Mass_Ticket_Finder.Domain.Models;

/*
 * This class contains all the information about a game
 */
public class Game
{
    public int MassGameId { get; set; }
    public string GameName { get; set; } = string.Empty;
    public string GameIdentifier { get; set; } = string.Empty;
    public DateTime StartDate { get; set; }
    public decimal TicketCost { get; set; }
    public string Odds { get; set; } = string.Empty;
    public List<PrizeTier> PrizeTiers { get; set; } = new();
    public int? ApproxTotalTickets { get; set; }
}