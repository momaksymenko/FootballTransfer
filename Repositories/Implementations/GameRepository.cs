using Data.Context;
using Data.Models.Entities;
using Microsoft.EntityFrameworkCore;

namespace Repositories.Implementations;

public sealed class GameRepository : Repository<Game>
{
    public GameRepository(FootballTransferDbContext context)
        : base(context)
    {
    }

    public async Task<List<Game>> GetByMonthAsync(DateOnly monthStart)
    {
        var nextMonthStart = monthStart.AddMonths(1);

        return await Context.Games
            .AsNoTracking()
            .Include(game => game.HomeClub)
            .Include(game => game.AwayClub)
            .Include(game => game.Competition)
            .Where(game => game.GameDate >= monthStart && game.GameDate < nextMonthStart)
            .OrderBy(game => game.GameDate)
            .ToListAsync();
    }

    public async Task<bool> IsStadiumBusyAsync(string stadiumName, DateOnly gameDate)
    {
        return await Context.Games.AnyAsync(game =>
            game.StadiumName == stadiumName &&
            game.GameDate == gameDate);
    }
}
