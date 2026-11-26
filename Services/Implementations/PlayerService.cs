using Data.Models.Entities;
using Repositories.Implementations;
using Repositories.Interfaces;
using Services.Dtos;
using Services.Dtos.Requests;

namespace Services.Implementations;

public sealed class PlayerService
{
    private readonly IRepository<Player> _playerRepository;
    private readonly IRepository<Club> _clubRepository;
    private readonly IRepository<Position> _positionRepository;
    private readonly PlayerRepository _playerDetailsRepository;
    private readonly PlayerValuationRepository _playerValuationRepository;
    private readonly IRepository<Competition> _competitionRepository;
    private readonly IUnitOfWork _unitOfWork;

    public PlayerService(
        IRepository<Player> playerRepository,
        IRepository<Club> clubRepository,
        IRepository<Position> positionRepository,
        PlayerRepository playerDetailsRepository,
        PlayerValuationRepository playerValuationRepository,
        IRepository<Competition> competitionRepository,
        IUnitOfWork unitOfWork)
    {
        _playerRepository = playerRepository;
        _clubRepository = clubRepository;
        _positionRepository = positionRepository;
        _playerDetailsRepository = playerDetailsRepository;
        _playerValuationRepository = playerValuationRepository;
        _competitionRepository = competitionRepository;
        _unitOfWork = unitOfWork;
    }

    public async Task<PagedResultDto<PlayerListItemDto>> GetPageAsync(
        string? search,
        int? clubId,
        string? positionName,
        int page,
        int pageSize)
    {
        var players = await _playerRepository.GetAllAsync();
        var clubs = await _clubRepository.GetAllAsync();
        var clubNames = clubs.ToDictionary(club => club.ClubId, club => club.Name);

        var filteredPlayers = players
            .Where(player => MatchesSearch(player, search))
            .Where(player => !clubId.HasValue || player.CurrentClubId == clubId)
            .Where(player => string.IsNullOrWhiteSpace(positionName) || player.PositionName == positionName)
            .OrderBy(player => player.LastName)
            .ThenBy(player => player.FirstName)
            .ToList();

        var validPage = Math.Max(page, 1);

        return new PagedResultDto<PlayerListItemDto>
        {
            Items = filteredPlayers
                .Skip((validPage - 1) * pageSize)
                .Take(pageSize)
                .Select(player => new PlayerListItemDto
                {
                    PlayerId = player.PlayerId,
                    FullName = CreateFullName(player),
                    ClubName = player.CurrentClubId.HasValue
                        ? clubNames.GetValueOrDefault(player.CurrentClubId.Value)
                        : null,
                    PositionName = player.PositionName,
                    ContractExpirationDate = player.ContractExpirationDate
                })
                .ToList(),
            TotalCount = filteredPlayers.Count,
            Page = validPage,
            PageSize = pageSize
        };
    }

    public async Task<PlayerManagementDto?> GetManagementAsync(int playerId)
    {
        var player = await _playerDetailsRepository.GetManagementDetailsAsync(playerId);

        if (player is null)
        {
            return null;
        }

        return new PlayerManagementDto
        {
            PlayerId = player.PlayerId,
            FullName = CreateFullName(player),
            ClubName = player.CurrentClub?.Name,
            PositionName = player.PositionName,
            SubPosition = player.SubPosition,
            Foot = player.Foot,
            HeightInCm = player.HeightInCm,
            DateOfBirth = player.DateOfBirth,
            AgentName = player.AgentName,
            ContractExpirationDate = player.ContractExpirationDate,
            ValuationHistory = player.PlayerValuations
                .OrderBy(valuation => valuation.ValuationDate)
                .Select(valuation => new PlayerValuationHistoryItemDto
                {
                    ValuationDate = valuation.ValuationDate,
                    MarketValueInEur = valuation.MarketValueInEur,
                    ClubName = valuation.Club?.Name,
                    CompetitionName = valuation.Competition?.Name
                })
                .ToList()
        };
    }

    public async Task<ServiceResultDto> CreateAsync(CreatePlayerRequestDto request)
    {
        var firstName = NullIfWhiteSpace(request.FirstName);
        var lastName = NullIfWhiteSpace(request.LastName);

        if (firstName is null && lastName is null)
        {
            return ServiceResultFactory.Failure("Ім’я", "Вкажіть ім’я або прізвище гравця.");
        }

        if (request.CurrentClubId.HasValue &&
            await _clubRepository.GetByIdAsync(request.CurrentClubId.Value) is null)
        {
            return ServiceResultFactory.Failure("Поточний клуб", "Оберіть клуб зі списку.");
        }

        var positionName = NullIfWhiteSpace(request.PositionName);

        if (positionName is not null && await _positionRepository.GetByIdAsync(positionName) is null)
        {
            return ServiceResultFactory.Failure("Позиція", "Оберіть позицію зі списку.");
        }

        var players = await _playerRepository.GetAllAsync();
        var playerId = players.Count == 0 ? 1 : players.Max(player => player.PlayerId) + 1;

        await _playerRepository.AddAsync(new Player
        {
            PlayerId = playerId,
            FirstName = firstName,
            LastName = lastName,
            CurrentClubId = request.CurrentClubId,
            PositionName = positionName
        });
        await _unitOfWork.SaveChangesAsync();

        return ServiceResultFactory.Success();
    }

    public async Task<ServiceResultDto> UpdateAgentAsync(UpdatePlayerAgentRequestDto request)
    {
        var player = await _playerRepository.GetByIdAsync(request.PlayerId);

        if (player is null)
        {
            return ServiceResultFactory.Failure("Агент", "Гравця не знайдено.");
        }

        player.AgentName = NullIfWhiteSpace(request.AgentName);
        await _unitOfWork.SaveChangesAsync();

        return ServiceResultFactory.Success();
    }

    public async Task<ServiceResultDto> UpdateContractExpirationDateAsync(
        UpdatePlayerContractExpirationDateRequestDto request)
    {
        var player = await _playerRepository.GetByIdAsync(request.PlayerId);

        if (player is null)
        {
            return ServiceResultFactory.Failure("Контракт", "Гравця не знайдено.");
        }

        var today = DateOnly.FromDateTime(DateTime.Today);

        if (player.ContractExpirationDate.HasValue &&
            player.ContractExpirationDate.Value > today.AddMonths(1))
        {
            return ServiceResultFactory.Failure(
                "Контракт",
                "Чинний контракт можна змінити лише протягом останнього місяця.");
        }

        if (request.ContractExpirationDate < today.AddDays(1))
        {
            return ServiceResultFactory.Failure("Контракт", "Нова дата завершення контракту має бути не раніше завтрашньої.");
        }

        player.ContractExpirationDate = request.ContractExpirationDate;
        await _unitOfWork.SaveChangesAsync();

        return ServiceResultFactory.Success();
    }

    public async Task<ServiceResultDto> AddValuationAsync(CreatePlayerValuationRequestDto request)
    {
        if (request.MarketValueInEur < 0)
        {
            return ServiceResultFactory.Failure("Ринкова вартість", "Ринкова вартість не може бути від’ємною.");
        }

        var player = await _playerRepository.GetByIdAsync(request.PlayerId);

        if (player is null)
        {
            return ServiceResultFactory.Failure("Гравець", "Гравця не знайдено.");
        }

        var competitionId = NullIfWhiteSpace(request.CompetitionId);

        if (competitionId is not null && await _competitionRepository.GetByIdAsync(competitionId) is null)
        {
            return ServiceResultFactory.Failure("Змагання (необов’язково)", "Оберіть змагання зі списку.");
        }

        var existingValuations = await _playerValuationRepository.GetByPlayerAsync(request.PlayerId);

        if (existingValuations.Any(valuation => valuation.ValuationDate == request.ValuationDate))
        {
            return ServiceResultFactory.Failure("Дата оцінки", "Оцінка на цю дату вже існує.");
        }

        await _playerValuationRepository.AddAsync(new PlayerValuation
        {
            PlayerId = request.PlayerId,
            ValuationDate = request.ValuationDate,
            ClubId = player.CurrentClubId,
            CompetitionId = competitionId,
            MarketValueInEur = request.MarketValueInEur
        });
        await _unitOfWork.SaveChangesAsync();

        return ServiceResultFactory.Success();
    }

    private static bool MatchesSearch(Player player, string? search)
    {
        if (string.IsNullOrWhiteSpace(search))
        {
            return true;
        }

        var fullName = CreateFullName(player);

        return fullName.Contains(search, StringComparison.OrdinalIgnoreCase);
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
