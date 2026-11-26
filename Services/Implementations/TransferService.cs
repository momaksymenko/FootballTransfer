using Data.Models.Entities;
using Repositories.Interfaces;
using Services.Dtos;
using Services.Dtos.Requests;

namespace Services.Implementations;

public sealed class TransferService
{
    private readonly IRepository<Transfer> _transferRepository;
    private readonly IRepository<Player> _playerRepository;
    private readonly IRepository<Club> _clubRepository;
    private readonly IUnitOfWork _unitOfWork;

    public TransferService(
        IRepository<Transfer> transferRepository,
        IRepository<Player> playerRepository,
        IRepository<Club> clubRepository,
        IUnitOfWork unitOfWork)
    {
        _transferRepository = transferRepository;
        _playerRepository = playerRepository;
        _clubRepository = clubRepository;
        _unitOfWork = unitOfWork;
    }

    public async Task<PagedResultDto<TransferListItemDto>> GetPageAsync(
        string? search,
        string? season,
        int page,
        int pageSize)
    {
        var transfers = await _transferRepository.GetAllAsync();
        var players = await _playerRepository.GetAllAsync();
        var clubs = await _clubRepository.GetAllAsync();
        var playerNames = players.ToDictionary(player => player.PlayerId, CreateFullName);
        var clubNames = clubs.ToDictionary(club => club.ClubId, club => club.Name);

        var filteredTransfers = transfers
            .Where(transfer => MatchesSearch(transfer, search, playerNames, clubNames))
            .Where(transfer => string.IsNullOrWhiteSpace(season) || transfer.TransferSeason == season)
            .OrderByDescending(transfer => transfer.TransferDate)
            .ToList();

        var validPage = Math.Max(page, 1);

        return new PagedResultDto<TransferListItemDto>
        {
            Items = filteredTransfers
                .Skip((validPage - 1) * pageSize)
                .Take(pageSize)
                .Select(transfer => new TransferListItemDto
                {
                    TransferId = transfer.TransferId,
                    TransferDate = transfer.TransferDate,
                    PlayerName = playerNames.GetValueOrDefault(transfer.PlayerId, "Невідомий гравець"),
                    FromClubName = clubNames.GetValueOrDefault(transfer.FromClubId, "Невідомий клуб"),
                    ToClubName = clubNames.GetValueOrDefault(transfer.ToClubId, "Невідомий клуб"),
                    TransferFee = transfer.TransferFee
                })
                .ToList(),
            TotalCount = filteredTransfers.Count,
            Page = validPage,
            PageSize = pageSize
        };
    }

    public async Task<List<string>> GetSeasonsAsync()
    {
        var transfers = await _transferRepository.GetAllAsync();

        return transfers
            .Where(transfer => !string.IsNullOrWhiteSpace(transfer.TransferSeason))
            .Select(transfer => transfer.TransferSeason!)
            .Distinct()
            .OrderByDescending(season => season)
            .ToList();
    }

    public async Task<ServiceResultDto> CreateAsync(CreateTransferRequestDto request)
    {
        if (request.FromClubId == request.ToClubId)
        {
            return ServiceResultFactory.Failure("Клуб призначення", "Клуб призначення має відрізнятися від клубу відправлення.");
        }

        if (request.TransferFee.HasValue && request.TransferFee.Value < 0)
        {
            return ServiceResultFactory.Failure("Сума трансферу", "Сума трансферу не може бути від’ємною.");
        }

        if (request.ContractExpirationDate <= request.TransferDate)
        {
            return ServiceResultFactory.Failure(
                "Дата завершення нового контракту",
                "Дата завершення нового контракту має бути пізнішою за дату трансферу.");
        }

        var player = await _playerRepository.GetByIdAsync(request.PlayerId);

        if (player is null)
        {
            return ServiceResultFactory.Failure("Гравець", "Оберіть гравця зі списку.");
        }

        if (!player.CurrentClubId.HasValue)
        {
            return ServiceResultFactory.Failure(
                "Гравець",
                "Неможливо оформити трансфер для гравця без поточного клубу.");
        }

        if (player.CurrentClubId != request.FromClubId)
        {
            return ServiceResultFactory.Failure(
                "Клуб відправлення",
                "Клуб відправлення має збігатися з поточним клубом гравця.");
        }

        if (await _clubRepository.GetByIdAsync(request.FromClubId) is null)
        {
            return ServiceResultFactory.Failure("Клуб відправлення", "Оберіть клуб зі списку.");
        }

        if (await _clubRepository.GetByIdAsync(request.ToClubId) is null)
        {
            return ServiceResultFactory.Failure("Клуб призначення", "Оберіть клуб зі списку.");
        }

        await using var transaction = await _unitOfWork.BeginTransactionAsync();

        try
        {
            await _transferRepository.AddAsync(new Transfer
            {
                PlayerId = request.PlayerId,
                TransferDate = request.TransferDate,
                FromClubId = request.FromClubId,
                ToClubId = request.ToClubId,
                TransferSeason = CreateSeason(request.TransferDate),
                TransferFee = request.TransferFee
            });
            player.CurrentClubId = request.ToClubId;
            player.ContractExpirationDate = request.ContractExpirationDate;
            await _unitOfWork.SaveChangesAsync();
            await transaction.CommitAsync();

            return ServiceResultFactory.Success();
        }
        catch
        {
            await transaction.RollbackAsync();
            throw;
        }
    }

    private static bool MatchesSearch(
        Transfer transfer,
        string? search,
        IReadOnlyDictionary<int, string> playerNames,
        IReadOnlyDictionary<int, string> clubNames)
    {
        if (string.IsNullOrWhiteSpace(search))
        {
            return true;
        }

        return playerNames.GetValueOrDefault(transfer.PlayerId, string.Empty)
                   .Contains(search, StringComparison.OrdinalIgnoreCase) ||
               clubNames.GetValueOrDefault(transfer.FromClubId, string.Empty)
                   .Contains(search, StringComparison.OrdinalIgnoreCase) ||
               clubNames.GetValueOrDefault(transfer.ToClubId, string.Empty)
                   .Contains(search, StringComparison.OrdinalIgnoreCase);
    }

    private static string CreateFullName(Player player)
    {
        return string.Join(" ", new[] { player.FirstName, player.LastName }
            .Where(value => !string.IsNullOrWhiteSpace(value)));
    }

    private static string CreateSeason(DateOnly transferDate)
    {
        var startingYear = transferDate.Month >= 7 ? transferDate.Year : transferDate.Year - 1;
        return $"{startingYear}/{startingYear + 1}";
    }
}
