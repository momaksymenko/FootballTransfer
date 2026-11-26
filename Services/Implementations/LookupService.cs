using Data.Models.Entities;
using Repositories.Implementations;
using Repositories.Interfaces;
using Services.Dtos;

namespace Services.Implementations;

public sealed class LookupService
{
    private readonly IRepository<Club> _clubRepository;
    private readonly IRepository<Country> _countryRepository;
    private readonly IRepository<Player> _allPlayerRepository;
    private readonly PlayerRepository _playerRepository;
    private readonly IRepository<Competition> _competitionRepository;
    private readonly IRepository<Stadium> _stadiumRepository;
    private readonly IRepository<Position> _positionRepository;

    public LookupService(
        IRepository<Club> clubRepository,
        IRepository<Country> countryRepository,
        IRepository<Player> allPlayerRepository,
        PlayerRepository playerRepository,
        IRepository<Competition> competitionRepository,
        IRepository<Stadium> stadiumRepository,
        IRepository<Position> positionRepository)
    {
        _clubRepository = clubRepository;
        _countryRepository = countryRepository;
        _allPlayerRepository = allPlayerRepository;
        _playerRepository = playerRepository;
        _competitionRepository = competitionRepository;
        _stadiumRepository = stadiumRepository;
        _positionRepository = positionRepository;
    }

    public async Task<List<SelectOptionDto>> GetClubOptionsAsync()
    {
        var clubs = await _clubRepository.GetAllAsync();

        return clubs
            .OrderBy(club => club.Name)
            .Select(club => new SelectOptionDto
            {
                Value = club.ClubId.ToString(),
                Text = club.Name
            })
            .ToList();
    }

    public async Task<List<SelectOptionDto>> GetCountryOptionsAsync()
    {
        var countries = await _countryRepository.GetAllAsync();

        return countries
            .OrderBy(country => country.CountryName)
            .Select(country => new SelectOptionDto
            {
                Value = country.CountryName,
                Text = country.CountryName
            })
            .ToList();
    }

    public async Task<List<SelectOptionDto>> GetPlayerOptionsAsync()
    {
        var players = await _allPlayerRepository.GetAllAsync();

        return players
            .OrderBy(player => player.LastName)
            .ThenBy(player => player.FirstName)
            .Select(player => new SelectOptionDto
            {
                Value = player.PlayerId.ToString(),
                Text = (player.LastName ?? string.Empty) + " " + (player.FirstName ?? string.Empty)
            })
            .ToList();
    }

    public async Task<List<SelectOptionDto>> GetTransferPlayerOptionsAsync()
    {
        var players = await _allPlayerRepository.GetAllAsync();

        return players
            .Where(player => player.CurrentClubId.HasValue)
            .OrderBy(player => player.LastName)
            .ThenBy(player => player.FirstName)
            .Select(player => new SelectOptionDto
            {
                Value = player.PlayerId.ToString(),
                Text = (player.LastName ?? string.Empty) + " " + (player.FirstName ?? string.Empty)
            })
            .ToList();
    }

    public async Task<SelectOptionDto?> GetCurrentClubOptionAsync(int playerId)
    {
        var player = await _allPlayerRepository.GetByIdAsync(playerId);

        if (player?.CurrentClubId is not int clubId)
        {
            return null;
        }

        var club = await _clubRepository.GetByIdAsync(clubId);

        if (club is null)
        {
            return null;
        }

        return new SelectOptionDto
        {
            Value = club.ClubId.ToString(),
            Text = club.Name
        };
    }

    public async Task<List<SelectOptionDto>> GetFreePlayerOptionsAsync()
    {
        var players = await _playerRepository.GetFreeAgentsAsync();

        return players
            .OrderBy(player => player.LastName)
            .ThenBy(player => player.FirstName)
            .Select(player => new SelectOptionDto
            {
                Value = player.PlayerId.ToString(),
                Text = (player.LastName ?? string.Empty) + " " + (player.FirstName ?? string.Empty)
            })
            .ToList();
    }

    public async Task<List<SelectOptionDto>> GetCompetitionOptionsAsync()
    {
        var competitions = await _competitionRepository.GetAllAsync();

        return competitions
            .OrderBy(competition => competition.Name)
            .Select(competition => new SelectOptionDto
            {
                Value = competition.CompetitionId,
                Text = competition.Name
            })
            .ToList();
    }

    public async Task<List<SelectOptionDto>> GetStadiumOptionsAsync()
    {
        var stadiums = await _stadiumRepository.GetAllAsync();

        return stadiums
            .OrderBy(stadium => stadium.StadiumName)
            .Select(stadium => new SelectOptionDto
            {
                Value = stadium.StadiumName,
                Text = stadium.StadiumName
            })
            .ToList();
    }

    public async Task<List<SelectOptionDto>> GetPositionOptionsAsync()
    {
        var positions = await _positionRepository.GetAllAsync();

        return positions
            .OrderBy(position => position.PositionName)
            .Select(position => new SelectOptionDto
            {
                Value = position.PositionName,
                Text = position.PositionName
            })
            .ToList();
    }
}
