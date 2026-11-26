using Data.Context;
using Data.Models.Entities;
using Microsoft.EntityFrameworkCore;

namespace Repositories.Implementations;

public sealed class PlayerValuationRepository : Repository<PlayerValuation>
{
    public PlayerValuationRepository(FootballTransferDbContext context)
        : base(context)
    {
    }

    public async Task<List<PlayerValuation>> GetByPlayerAsync(int playerId)
    {
        return await Context.PlayerValuations
            .AsNoTracking()
            .Include(valuation => valuation.Club)
            .Include(valuation => valuation.Competition)
            .Where(valuation => valuation.PlayerId == playerId)
            .OrderBy(valuation => valuation.ValuationDate)
            .ToListAsync();
    }
}
