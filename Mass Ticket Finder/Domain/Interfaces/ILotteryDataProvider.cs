using Mass_Ticket_Finder.Domain.Models;

namespace Mass_Ticket_Finder.Domain.Interfaces;

/*
 * Interface for the data provider. Responsible for getting the data
 * from the data source (API, DB, etc.) and returning a list of games
 */
public interface ILotteryDataProvider
{
    Task<List<Game>> GetGames(CancellationToken cancellationToken);
}