using Data.Context;
using Data.Models.Entities;
using Microsoft.EntityFrameworkCore;

namespace Repositories.Implementations;

public sealed class TransferRepository : Repository<Transfer>
{
    public TransferRepository(FootballTransferDbContext context)
        : base(context)
    {
    }

    public async Task<List<Transfer>> GetByPlayerAsync(int playerId)
    {
        return await Context.Transfers
            .AsNoTracking()
            .Include(transfer => transfer.FromClub)
            .Include(transfer => transfer.ToClub)
            .Where(transfer => transfer.PlayerId == playerId)
            .OrderByDescending(transfer => transfer.TransferDate)
            .ToListAsync();
    }

    public async Task<List<Transfer>> GetByClubAsync(int clubId)
    {
        return await Context.Transfers
            .AsNoTracking()
            .Include(transfer => transfer.Player)
            .Where(transfer => transfer.FromClubId == clubId || transfer.ToClubId == clubId)
            .OrderByDescending(transfer => transfer.TransferDate)
            .ToListAsync();
    }
}
