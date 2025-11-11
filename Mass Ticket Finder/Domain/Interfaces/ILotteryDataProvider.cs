using Mass_Ticket_Finder.Domain.Models;

namespace Mass_Ticket_Finder.Domain.Interfaces;

public interface ILotteryDataProvider
{
    Task<List<Game>> GetGames(CancellationToken cancellationToken);
}