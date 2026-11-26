using Data.Models.Entities;
using Data.Models.Relations;
using Repositories.Implementations;
using Repositories.Interfaces;
using Services.Dtos;
using Services.Dtos.Requests;

namespace Services.Implementations;

public sealed class CompetitionService
{
    private readonly IRepository<Competition> _competitionRepository;
    private readonly IRepository<ClubCompetition> _clubCompetitionRepository;
    private readonly IRepository<Club> _clubRepository;
    private readonly IRepository<Country> _countryRepository;
    private readonly IRepository<Game> _gameRepository;
    private readonly CompetitionRepository _competitionDetailsRepository;
    private readonly IUnitOfWork _unitOfWork;

    public CompetitionService(
        IRepository<Competition> competitionRepository,
        IRepository<ClubCompetition> clubCompetitionRepository,
        IRepository<Club> clubRepository,
        IRepository<Country> countryRepository,
        IRepository<Game> gameRepository,
        CompetitionRepository competitionDetailsRepository,
        IUnitOfWork unitOfWork)
    {
        _competitionRepository = competitionRepository;
        _clubCompetitionRepository = clubCompetitionRepository;
        _clubRepository = clubRepository;
        _countryRepository = countryRepository;
        _gameRepository = gameRepository;
        _competitionDetailsRepository = competitionDetailsRepository;
        _unitOfWork = unitOfWork;
    }

    public async Task<PagedResultDto<CompetitionListItemDto>> GetPageAsync(
        string? search,
        string? countryName,
        int page,
        int pageSize)
    {
        var competitions = await _competitionRepository.GetAllAsync();
        var clubCompetitions = await _clubCompetitionRepository.GetAllAsync();

        var filteredCompetitions = competitions
            .Where(competition => MatchesSearch(competition, search))
            .Where(competition => string.IsNullOrWhiteSpace(countryName) ||
                                  competition.CountryName == countryName)
            .OrderBy(competition => competition.Name)
            .ToList();

        return CreatePage(filteredCompetitions, clubCompetitions, page, pageSize);
    }

    public async Task<CompetitionDetailsDto?> GetDetailsAsync(string competitionId)
    {
        var competition = await _competitionDetailsRepository.GetWithClubsAsync(competitionId);

        if (competition is null)
        {
            return null;
        }

        return new CompetitionDetailsDto
        {
            CompetitionId = competition.CompetitionId,
            CompetitionCode = competition.CompetitionCode,
            Name = competition.Name,
            CountryName = competition.CountryName,
            Type = competition.Type,
            Clubs = competition.ClubCompetitions
                .OrderBy(clubCompetition => clubCompetition.Club.Name)
                .Select(clubCompetition => new CompetitionClubListItemDto
                {
                    ClubId = clubCompetition.ClubId,
                    ClubName = clubCompetition.Club.Name,
                    StadiumName = clubCompetition.Club.StadiumName,
                    CoachName = clubCompetition.Club.CoachName,
                    PlayerCount = clubCompetition.Club.CurrentPlayers.Count
                })
                .ToList()
        };
    }

    public async Task<ServiceResultDto> CreateAsync(CreateCompetitionRequestDto request)
    {
        var competitionId = request.CompetitionId?.Trim();
        var name = request.Name?.Trim();

        if (string.IsNullOrWhiteSpace(competitionId))
        {
            return ServiceResultFactory.Failure("Код змагання", "Вкажіть код змагання.");
        }

        if (string.IsNullOrWhiteSpace(name))
        {
            return ServiceResultFactory.Failure("Назва", "Вкажіть назву змагання.");
        }

        if (competitionId.Length > 30)
        {
            return ServiceResultFactory.Failure("Код змагання", "Код не може містити більше 30 символів.");
        }

        if (name.Length > 150)
        {
            return ServiceResultFactory.Failure("Назва", "Назва не може містити більше 150 символів.");
        }

        if (await _competitionRepository.GetByIdAsync(competitionId) is not null)
        {
            return ServiceResultFactory.Failure("Код змагання", "Змагання з таким кодом уже існує.");
        }

        var countryName = string.IsNullOrWhiteSpace(request.CountryName) ? null : request.CountryName.Trim();

        if (countryName is not null && await _countryRepository.GetByIdAsync(countryName) is null)
        {
            return ServiceResultFactory.Failure("Країна", "Оберіть країну зі списку.");
        }

        await _competitionRepository.AddAsync(new Competition
        {
            CompetitionId = competitionId,
            Name = name,
            CountryName = countryName,
            Type = string.IsNullOrWhiteSpace(request.Type) ? null : request.Type.Trim()
        });
        await _unitOfWork.SaveChangesAsync();

        return ServiceResultFactory.Success();
    }

    public async Task<ServiceResultDto> AssignClubAsync(AssignClubToCompetitionRequestDto request)
    {
        if (string.IsNullOrWhiteSpace(request.CompetitionId) ||
            await _competitionRepository.GetByIdAsync(request.CompetitionId) is null)
        {
            return ServiceResultFactory.Failure("Змагання", "Змагання не знайдено.");
        }

        if (await _clubRepository.GetByIdAsync(request.ClubId) is null)
        {
            return ServiceResultFactory.Failure("Клуб", "Клуб не знайдено.");
        }

        var existingClubCompetition = await _clubCompetitionRepository.GetByIdAsync(
            request.ClubId,
            request.CompetitionId);

        if (existingClubCompetition is not null)
        {
            return ServiceResultFactory.Failure("Клуб", "Цей клуб уже додано до змагання.");
        }

        await _clubCompetitionRepository.AddAsync(new ClubCompetition
        {
            ClubId = request.ClubId,
            CompetitionId = request.CompetitionId
        });
        await _unitOfWork.SaveChangesAsync();

        return ServiceResultFactory.Success();
    }

    public async Task<ServiceResultDto> RemoveClubAsync(RemoveClubFromCompetitionRequestDto request)
    {
        var clubCompetition = await _clubCompetitionRepository.GetByIdAsync(
            request.ClubId,
            request.CompetitionId);

        if (clubCompetition is null)
        {
            return ServiceResultFactory.Failure("Клуб", "Клуб не входить до цього змагання.");
        }

        var games = await _gameRepository.GetAllAsync();
        var hasGames = games.Any(game =>
            game.CompetitionId == request.CompetitionId &&
            (game.HomeClubId == request.ClubId || game.AwayClubId == request.ClubId));

        if (hasGames)
        {
            return ServiceResultFactory.Failure(
                "Клуб",
                "Неможливо прибрати клуб зі змагання, поки для нього є матчі в цьому змаганні.");
        }

        _clubCompetitionRepository.Remove(clubCompetition);
        await _unitOfWork.SaveChangesAsync();

        return ServiceResultFactory.Success();
    }

    private static bool MatchesSearch(Competition competition, string? search)
    {
        if (string.IsNullOrWhiteSpace(search))
        {
            return true;
        }

        return competition.Name.Contains(search, StringComparison.OrdinalIgnoreCase) ||
               competition.CompetitionId.Contains(search, StringComparison.OrdinalIgnoreCase) ||
               (competition.CompetitionCode?.Contains(search, StringComparison.OrdinalIgnoreCase) ?? false);
    }

    private static PagedResultDto<CompetitionListItemDto> CreatePage(
        List<Competition> competitions,
        List<ClubCompetition> clubCompetitions,
        int page,
        int pageSize)
    {
        var validPage = Math.Max(page, 1);

        return new PagedResultDto<CompetitionListItemDto>
        {
            Items = competitions
                .Skip((validPage - 1) * pageSize)
                .Take(pageSize)
                .Select(competition => new CompetitionListItemDto
                {
                    CompetitionId = competition.CompetitionId,
                    CompetitionCode = competition.CompetitionCode,
                    Name = competition.Name,
                    CountryName = competition.CountryName,
                    ClubCount = clubCompetitions.Count(item =>
                        item.CompetitionId == competition.CompetitionId)
                })
                .ToList(),
            TotalCount = competitions.Count,
            Page = validPage,
            PageSize = pageSize
        };
    }
}
