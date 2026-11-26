using Repositories.Implementations;
using Repositories.Interfaces;
using Data.Models.Entities;
using Services.Dtos;
using Services.Dtos.Requests;

namespace Services.Implementations;

public sealed class GameService
{
    private readonly GameRepository _gameRepository;
    private readonly IRepository<Game> _allGameRepository;
    private readonly IRepository<Competition> _competitionRepository;
    private readonly IRepository<Club> _clubRepository;
    private readonly IRepository<Stadium> _stadiumRepository;
    private readonly IUnitOfWork _unitOfWork;

    public GameService(
        GameRepository gameRepository,
        IRepository<Game> allGameRepository,
        IRepository<Competition> competitionRepository,
        IRepository<Club> clubRepository,
        IRepository<Stadium> stadiumRepository,
        IUnitOfWork unitOfWork)
    {
        _gameRepository = gameRepository;
        _allGameRepository = allGameRepository;
        _competitionRepository = competitionRepository;
        _clubRepository = clubRepository;
        _stadiumRepository = stadiumRepository;
        _unitOfWork = unitOfWork;
    }

    public async Task<List<GameCalendarItemDto>> GetCalendarAsync(
        DateOnly monthStart,
        int? clubId,
        string? stadiumName,
        string? competitionId)
    {
        var games = await _gameRepository.GetByMonthAsync(monthStart);

        return games
            .Where(game => !clubId.HasValue ||
                           game.HomeClubId == clubId ||
                           game.AwayClubId == clubId)
            .Where(game => string.IsNullOrWhiteSpace(stadiumName) ||
                           game.StadiumName == stadiumName)
            .Where(game => string.IsNullOrWhiteSpace(competitionId) ||
                           game.CompetitionId == competitionId)
            .Select(game => new GameCalendarItemDto
            {
                GameId = game.GameId,
                GameDate = game.GameDate,
                HomeClubName = game.HomeClub.Name,
                AwayClubName = game.AwayClub.Name,
                StadiumName = game.StadiumName,
                CompetitionName = game.Competition.Name
            })
            .ToList();
    }

    public async Task<List<DateOnly>> GetAvailableMonthsAsync()
    {
        var games = await _allGameRepository.GetAllAsync();

        return games
            .Where(game => game.GameDate.HasValue)
            .Select(game => new DateOnly(game.GameDate!.Value.Year, game.GameDate.Value.Month, 1))
            .Distinct()
            .OrderByDescending(month => month)
            .ToList();
    }

    public async Task<ServiceResultDto> CreateAsync(CreateGameRequestDto request)
    {
        if (request.HomeClubId == request.AwayClubId)
        {
            return ServiceResultFactory.Failure("Гостьовий клуб", "Домашній і гостьовий клуби мають відрізнятися.");
        }

        if (await _competitionRepository.GetByIdAsync(request.CompetitionId) is null)
        {
            return ServiceResultFactory.Failure("Змагання", "Оберіть змагання зі списку.");
        }

        if (await _clubRepository.GetByIdAsync(request.HomeClubId) is null)
        {
            return ServiceResultFactory.Failure("Домашній клуб", "Оберіть клуб зі списку.");
        }

        if (await _clubRepository.GetByIdAsync(request.AwayClubId) is null)
        {
            return ServiceResultFactory.Failure("Гостьовий клуб", "Оберіть клуб зі списку.");
        }

        var stadiumName = string.IsNullOrWhiteSpace(request.StadiumName) ? null : request.StadiumName.Trim();

        if (stadiumName is null)
        {
            return ServiceResultFactory.Failure("Стадіон", "Оберіть стадіон зі списку.");
        }

        if (await _stadiumRepository.GetByIdAsync(stadiumName) is null)
        {
            return ServiceResultFactory.Failure("Стадіон", "Оберіть стадіон зі списку.");
        }

        if (await _gameRepository.IsStadiumBusyAsync(stadiumName, request.GameDate))
        {
            return ServiceResultFactory.Failure("Стадіон", "На цьому стадіоні вже є матч у вибрану дату.");
        }

        var games = await _allGameRepository.GetAllAsync();
        var gameId = games.Count == 0 ? 1 : games.Max(game => game.GameId) + 1;

        await _allGameRepository.AddAsync(new Game
        {
            GameId = gameId,
            CompetitionId = request.CompetitionId,
            Season = request.GameDate.Month >= 7 ? request.GameDate.Year : request.GameDate.Year - 1,
            GameDate = request.GameDate,
            HomeClubId = request.HomeClubId,
            AwayClubId = request.AwayClubId,
            StadiumName = stadiumName
        });
        await _unitOfWork.SaveChangesAsync();

        return ServiceResultFactory.Success();
    }

    public async Task<ServiceResultDto> CancelAsync(int gameId)
    {
        var game = await _allGameRepository.GetByIdAsync(gameId);

        if (game is null)
        {
            return ServiceResultFactory.Failure("Матч", "Матч уже не існує або був скасований.");
        }

        _allGameRepository.Remove(game);
        await _unitOfWork.SaveChangesAsync();

        return ServiceResultFactory.Success();
    }
}
