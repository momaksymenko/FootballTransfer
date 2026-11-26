using Data.Context;
using Data.Models.Entities;
using Microsoft.EntityFrameworkCore;

namespace Repositories.Implementations;

public sealed class ClubRepository : Repository<Club>
{
    public ClubRepository(FootballTransferDbContext context)
        : base(context)
    {
    }

    public async Task<Club?> GetWithCurrentPlayersAsync(int clubId)
    {
        return await Context.Clubs
            .Include(club => club.Stadium)
            .Include(club => club.CurrentPlayers)
                .ThenInclude(player => player.Position)
            .SingleOrDefaultAsync(club => club.ClubId == clubId);
    }

    public async Task<List<Club>> GetByCompetitionAsync(string competitionId)
    {
        return await Context.ClubCompetitions
            .AsNoTracking()
            .Where(clubCompetition => clubCompetition.CompetitionId == competitionId)
            .Select(clubCompetition => clubCompetition.Club)
            .OrderBy(club => club.Name)
            .ToListAsync();
    }
}
