using Data.Context;
using Data.Models.Entities;
using Microsoft.EntityFrameworkCore;

namespace Repositories.Implementations;

public sealed class CompetitionRepository : Repository<Competition>
{
    public CompetitionRepository(FootballTransferDbContext context)
        : base(context)
    {
    }

    public async Task<Competition?> GetWithClubsAsync(string competitionId)
    {
        return await Context.Competitions
            .Include(competition => competition.ClubCompetitions)
                .ThenInclude(clubCompetition => clubCompetition.Club)
                    .ThenInclude(club => club.CurrentPlayers)
            .SingleOrDefaultAsync(competition => competition.CompetitionId == competitionId);
    }

    public async Task<List<Competition>> GetByCountryAsync(string? countryName)
    {
        var query = Context.Competitions.AsNoTracking();

        if (!string.IsNullOrWhiteSpace(countryName))
        {
            query = query.Where(competition => competition.CountryName == countryName);
        }

        return await query
            .OrderBy(competition => competition.Name)
            .ToListAsync();
    }
}
