using Data.Context;
using Data.Models.Entities;
using Microsoft.EntityFrameworkCore;

namespace Repositories.Implementations;

public sealed class PlayerRepository : Repository<Player>
{
    public PlayerRepository(FootballTransferDbContext context)
        : base(context)
    {
    }

    public async Task<Player?> GetManagementDetailsAsync(int playerId)
    {
        return await Context.Players
            .Include(player => player.CurrentClub)
            .Include(player => player.Position)
            .Include(player => player.PlayerValuations)
                .ThenInclude(valuation => valuation.Competition)
            .Include(player => player.PlayerValuations)
                .ThenInclude(valuation => valuation.Club)
            .SingleOrDefaultAsync(player => player.PlayerId == playerId);
    }

    public async Task<List<Player>> GetFreeAgentsAsync()
    {
        return await Context.Players
            .AsNoTracking()
            .Where(player => player.CurrentClubId == null)
            .OrderBy(player => player.LastName)
            .ThenBy(player => player.FirstName)
            .ToListAsync();
    }

    public async Task<List<Player>> GetByClubAsync(int clubId)
    {
        return await Context.Players
            .AsNoTracking()
            .Include(player => player.Position)
            .Where(player => player.CurrentClubId == clubId)
            .OrderBy(player => player.LastName)
            .ThenBy(player => player.FirstName)
            .ToListAsync();
    }
}
