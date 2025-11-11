namespace Mass_Ticket_Finder.Domain.Models;

/*
 * contains all the information about a prize tier
 */
public class PrizeTier
{
    public int TierNumber { get; set; }
    public decimal PrizeAmount { get; set; }
    public int TotalPrizes { get; set; }
    public int PaidPrizes { get; set; }
    public int PrizesRemaining { get; set; }
    public string PrizeDescription { get; set; } = string.Empty;
    public string Odds { get; set; } = string.Empty;
    public string Type { get; set; } = string.Empty;
}