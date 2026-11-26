using Data.Models.Entities;
using Data.Models.Relations;
using Repositories.Implementations;
using Repositories.Interfaces;
using Services.Dtos;
using Services.Dtos.Requests;

namespace Services.Implementations;

public sealed class ClubService
{
    private readonly IRepository<Club> _clubRepository;
    private readonly IRepository<ClubCompetition> _clubCompetitionRepository;
    private readonly IRepository<Competition> _competitionRepository;
    private readonly IRepository<Stadium> _stadiumRepository;
    private readonly IRepository<Position> _positionRepository;
    private readonly IRepository<Player> _playerRepository;
    private readonly ClubRepository _clubDetailsRepository;
    private readonly IUnitOfWork _unitOfWork;

    public ClubService(
        IRepository<Club> clubRepository,
        IRepository<ClubCompetition> clubCompetitionRepository,
        IRepository<Competition> competitionRepository,
        IRepository<Stadium> stadiumRepository,
        IRepository<Position> positionRepository,
        IRepository<Player> playerRepository,
        ClubRepository clubDetailsRepository,
        IUnitOfWork unitOfWork)
    {
        _clubRepository = clubRepository;
        _clubCompetitionRepository = clubCompetitionRepository;
        _competitionRepository = competitionRepository;
        _stadiumRepository = stadiumRepository;
        _positionRepository = positionRepository;
        _playerRepository = playerRepository;
        _clubDetailsRepository = clubDetailsRepository;
        _unitOfWork = unitOfWork;
    }

    public async Task<PagedResultDto<ClubListItemDto>> GetPageAsync(
        string? search,
        string? competitionId,
        string? stadiumName,
        int page,
        int pageSize)
    {
        var clubs = await _clubRepository.GetAllAsync();
        var clubCompetitions = await _clubCompetitionRepository.GetAllAsync();
        var competitions = await _competitionRepository.GetAllAsync();
        var competitionNamesById = competitions.ToDictionary(
            competition => competition.CompetitionId,
            competition => competition.Name);
        var competitionNames = clubCompetitions
            .GroupBy(clubCompetition => clubCompetition.ClubId)
            .ToDictionary(
                group => group.Key,
                group => string.Join(", ", group
                    .Select(item => competitionNamesById.GetValueOrDefault(item.CompetitionId))
                    .Where(name => !string.IsNullOrWhiteSpace(name))));

        var filteredClubs = clubs
            .Where(club => MatchesSearch(club, search))
            .Where(club => string.IsNullOrWhiteSpace(stadiumName) || club.StadiumName == stadiumName)
            .Where(club => string.IsNullOrWhiteSpace(competitionId) ||
                           clubCompetitions.Any(item =>
                               item.ClubId == club.ClubId &&
                               item.CompetitionId == competitionId))
            .OrderBy(club => club.Name)
            .ToList();

        var validPage = Math.Max(page, 1);

        return new PagedResultDto<ClubListItemDto>
        {
            Items = filteredClubs
                .Skip((validPage - 1) * pageSize)
                .Take(pageSize)
                .Select(club => new ClubListItemDto
                {
                    ClubId = club.ClubId,
                    ClubCode = club.ClubCode,
                    Name = club.Name,
                    CompetitionName = competitionNames.GetValueOrDefault(club.ClubId),
                    StadiumName = club.StadiumName,
                    CoachName = club.CoachName
                })
                .ToList(),
            TotalCount = filteredClubs.Count,
            Page = validPage,
            PageSize = pageSize
        };
    }

    public async Task<ClubManagementDto?> GetManagementAsync(int clubId)
    {
        var club = await _clubDetailsRepository.GetWithCurrentPlayersAsync(clubId);

        if (club is null)
        {
            return null;
        }

        var clubCompetitions = await _clubCompetitionRepository.GetAllAsync();
        var competitions = await _competitionRepository.GetAllAsync();
        var competitionNames = competitions.ToDictionary(
            competition => competition.CompetitionId,
            competition => competition.Name);
        var competitionName = string.Join(
            ", ",
            clubCompetitions
            .Where(clubCompetition => clubCompetition.ClubId == club.ClubId)
            .Select(clubCompetition => competitionNames.GetValueOrDefault(clubCompetition.CompetitionId))
            .Where(name => !string.IsNullOrWhiteSpace(name)));

        return new ClubManagementDto
        {
            ClubId = club.ClubId,
            Name = club.Name,
            CompetitionName = competitionName,
            CoachName = club.CoachName,
            StadiumName = club.StadiumName,
            Squad = club.CurrentPlayers
                .OrderBy(player => player.LastName)
                .Select(player => new ClubSquadItemDto
                {
                    PlayerId = player.PlayerId,
                    FullName = CreateFullName(player),
                    PositionName = player.PositionName,
                    ContractExpirationDate = player.ContractExpirationDate
                })
                .ToList(),
            PositionCounts = club.CurrentPlayers
                .Where(player => !string.IsNullOrWhiteSpace(player.PositionName))
                .GroupBy(player => player.PositionName!)
                .OrderBy(group => group.Key)
                .Select(group => new PositionCountDto
                {
                    PositionName = group.Key,
                    PlayerCount = group.Count()
                })
                .ToList()
        };
    }

    public async Task<ServiceResultDto> CreateAsync(CreateClubRequestDto request)
    {
        var name = request.Name?.Trim();

        if (string.IsNullOrWhiteSpace(name))
        {
            return ServiceResultFactory.Failure("Назва", "Вкажіть назву клубу.");
        }

        if (name.Length > 150)
        {
            return ServiceResultFactory.Failure("Назва", "Назва не може містити більше 150 символів.");
        }

        if (!string.IsNullOrWhiteSpace(request.StadiumName) &&
            await _stadiumRepository.GetByIdAsync(request.StadiumName) is null)
        {
            return ServiceResultFactory.Failure("Стадіон", "Оберіть стадіон зі списку.");
        }

        var clubs = await _clubRepository.GetAllAsync();
        var clubId = clubs.Count == 0 ? 1 : clubs.Max(club => club.ClubId) + 1;

        await _clubRepository.AddAsync(new Club
        {
            ClubId = clubId,
            ClubCode = NullIfWhiteSpace(request.ClubCode),
            Name = name,
            StadiumName = NullIfWhiteSpace(request.StadiumName),
            CoachName = NullIfWhiteSpace(request.CoachName)
        });
        await _unitOfWork.SaveChangesAsync();

        return ServiceResultFactory.Success();
    }

    public async Task<ServiceResultDto> UpdateSettingsAsync(UpdateClubSettingsRequestDto request)
    {
        var club = await _clubRepository.GetByIdAsync(request.ClubId);

        if (club is null)
        {
            return ServiceResultFactory.Failure("Клуб", "Клуб не знайдено.");
        }

        var stadiumName = NullIfWhiteSpace(request.StadiumName);

        if (stadiumName is not null && await _stadiumRepository.GetByIdAsync(stadiumName) is null)
        {
            return ServiceResultFactory.Failure("Стадіон", "Оберіть стадіон зі списку.");
        }

        club.CoachName = NullIfWhiteSpace(request.CoachName);
        club.StadiumName = stadiumName;
        await _unitOfWork.SaveChangesAsync();

        return ServiceResultFactory.Success();
    }

    public async Task<ServiceResultDto> AssignPlayerAsync(AssignPlayerToClubRequestDto request)
    {
        var player = await _playerRepository.GetByIdAsync(request.PlayerId);

        if (player is null)
        {
            return ServiceResultFactory.Failure("Гравець", "Гравця не знайдено.");
        }

        if (player.CurrentClubId.HasValue)
        {
            return ServiceResultFactory.Failure("Гравець", "Можна додати лише гравця без поточного клубу.");
        }

        if (await _clubRepository.GetByIdAsync(request.ClubId) is null)
        {
            return ServiceResultFactory.Failure("Клуб", "Клуб не знайдено.");
        }

        var positionName = NullIfWhiteSpace(request.PositionName);

        if (positionName is null || await _positionRepository.GetByIdAsync(positionName) is null)
        {
            return ServiceResultFactory.Failure("Позиція", "Оберіть позицію зі списку.");
        }

        player.CurrentClubId = request.ClubId;
        player.PositionName = positionName;
        await _unitOfWork.SaveChangesAsync();

        return ServiceResultFactory.Success();
    }

    public async Task<ServiceResultDto> ChangePlayerPositionAsync(ChangePlayerPositionRequestDto request)
    {
        var player = await _playerRepository.GetByIdAsync(request.PlayerId);
        var positionName = NullIfWhiteSpace(request.PositionName);

        if (player is null)
        {
            return ServiceResultFactory.Failure("Гравець", "Гравця не знайдено.");
        }

        if (positionName is null || await _positionRepository.GetByIdAsync(positionName) is null)
        {
            return ServiceResultFactory.Failure("Позиція", "Оберіть позицію зі списку.");
        }

        player.PositionName = positionName;
        await _unitOfWork.SaveChangesAsync();

        return ServiceResultFactory.Success();
    }

    public async Task<ServiceResultDto> ReleasePlayerAsync(ReleasePlayerFromClubRequestDto request)
    {
        var player = await _playerRepository.GetByIdAsync(request.PlayerId);

        if (player is null || player.CurrentClubId != request.ClubId)
        {
            return ServiceResultFactory.Failure("Гравець", "Вибраний гравець не належить цьому клубу.");
        }

        player.CurrentClubId = null;
        await _unitOfWork.SaveChangesAsync();

        return ServiceResultFactory.Success();
    }

    private static bool MatchesSearch(Club club, string? search)
    {
        if (string.IsNullOrWhiteSpace(search))
        {
            return true;
        }

        return club.Name.Contains(search, StringComparison.OrdinalIgnoreCase) ||
               (club.ClubCode?.Contains(search, StringComparison.OrdinalIgnoreCase) ?? false);
    }

    private static string CreateFullName(Player player)
    {
        return string.Join(" ", new[] { player.FirstName, player.LastName }
            .Where(value => !string.IsNullOrWhiteSpace(value)));
    }

    private static string? NullIfWhiteSpace(string? value)
    {
        return string.IsNullOrWhiteSpace(value) ? null : value.Trim();
    }
}
