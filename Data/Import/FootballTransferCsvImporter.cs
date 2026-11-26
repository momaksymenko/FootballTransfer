using System.Globalization;
using System.Text;
using CsvHelper;
using CsvHelper.Configuration;
using Data.Context;
using Data.Import.CsvModels;
using Data.Models.Entities;
using Data.Models.Relations;
using Microsoft.EntityFrameworkCore;

namespace Data.Import;

public sealed class FootballTransferCsvImporter
{
    private const int BatchSize = 500;
    private static readonly string[] DateFormats =
    [
        "yyyy-MM-dd HH:mm:ss",
        "yyyy-MM-dd"
    ];
    private readonly FootballTransferDbContext _context;
    private readonly string _sourceDataPath;

    public FootballTransferCsvImporter(FootballTransferDbContext context, string sourceDataPath)
    {
        _context = context;
        _sourceDataPath = sourceDataPath;
    }

    public void Import()
    {
        var competitions = Read<CompetitionCsvRow>("competitions.csv")
            .Where(x =>
                ImportSelection.CompetitionIds.Contains(x.CompetitionId ?? "") &&
                !string.IsNullOrWhiteSpace(x.Name) &&
                !string.IsNullOrWhiteSpace(x.CountryName))
            .ToList();

        var clubRows = Read<ClubCsvRow>("clubs.csv")
            .Where(x =>
                ImportSelection.CompetitionIds.Contains(x.DomesticCompetitionId ?? "") &&
                TryInt(x.ClubId, out _) &&
                !string.IsNullOrWhiteSpace(x.Name))
            .ToList();

        var clubIds = clubRows
            .Select(x => Int(x.ClubId))
            .ToHashSet();

        var transferRows = Read<TransferCsvRow>("transfers.csv");
        var valuationRows = Read<PlayerValuationCsvRow>("player_valuations.csv");

        var players = SelectPlayers(
            Read<PlayerCsvRow>("players.csv"), transferRows, valuationRows,clubIds);

        var playerIds = players
            .Select(x => x.PlayerId)
            .ToHashSet();

        var games = SelectGames(
            Read<GameCsvRow>("games.csv"),
            clubIds);

        var stadiums = CreateStadiums(clubRows, games);

        var stadiumNames = stadiums
            .Select(x => x.StadiumName)
            .ToHashSet(StringComparer.Ordinal);

        var positions = players
            .Where(x => !string.IsNullOrWhiteSpace(x.PositionName))
            .Select(x => x.PositionName!)
            .Distinct(StringComparer.Ordinal)
            .Select(x => new Position
            {
                PositionName = x
            })
            .ToList();

        var positionNames = positions
            .Select(x => x.PositionName)
            .ToHashSet(StringComparer.Ordinal);

        var countries = competitions
            .Select(x => new Country
            {
                CountryName = x.CountryName!,
                Confederation = NullIfWhiteSpace(x.Confederation)
            })
            .GroupBy(x => x.CountryName, StringComparer.Ordinal)
            .Select(x => x.First())
            .ToList();
        var countryNames = countries
            .Select(x => x.CountryName)
            .ToHashSet(StringComparer.Ordinal);

        var competitionEntities = competitions
            .Where(x => countryNames.Contains(x.CountryName!))
            .Select(x => new Competition
            {
                CompetitionId = x.CompetitionId!,
                CompetitionCode = NullIfWhiteSpace(x.CompetitionCode),
                Name = x.Name!,
                Type = NullIfWhiteSpace(x.Type),
                SubType = NullIfWhiteSpace(x.SubType),
                CountryName = x.CountryName!
            })
            .GroupBy(x => x.CompetitionId, StringComparer.Ordinal)
            .Select(x => x.First())
            .ToList();
        var competitionIds = competitionEntities
            .Select(x => x.CompetitionId)
            .ToHashSet(StringComparer.Ordinal);

        var clubs = clubRows
            .Where(x =>
                stadiumNames.Contains(NullIfWhiteSpace(x.StadiumName) ?? "") ||
                string.IsNullOrWhiteSpace(x.StadiumName))
            .Select(x => new Club
            {
                ClubId = Int(x.ClubId),
                ClubCode = NullIfWhiteSpace(x.ClubCode),
                Name = x.Name!,
                StadiumName = NullIfWhiteSpace(x.StadiumName),
                CoachName = NullIfWhiteSpace(x.CoachName)
            })
            .GroupBy(x => x.ClubId)
            .Select(x => x.First())
            .ToList();
        clubIds = clubs
            .Select(x => x.ClubId)
            .ToHashSet();

        players = players
            .Where(x =>
                (!x.CurrentClubId.HasValue || clubIds.Contains(x.CurrentClubId.Value)) &&
                (x.PositionName is null || positionNames.Contains(x.PositionName)))
            .ToList();

        playerIds = players
            .Select(x => x.PlayerId)
            .ToHashSet();

        games = games
            .Where(x =>
                competitionIds.Contains(x.CompetitionId) &&
                clubIds.Contains(x.HomeClubId) &&
                clubIds.Contains(x.AwayClubId) &&
                (x.StadiumName is null || stadiumNames.Contains(x.StadiumName)))
            .ToList();

        var clubCompetitions = clubRows
            .Where(x =>
                clubIds.Contains(Int(x.ClubId)) &&
                competitionIds.Contains(x.DomesticCompetitionId ?? ""))
            .Select(x => new ClubCompetition
            {
                ClubId = Int(x.ClubId),
                CompetitionId = x.DomesticCompetitionId!
            })
            .GroupBy(x => new { x.ClubId, x.CompetitionId })
            .Select(x => x.First())
            .ToList();

        var transfers = SelectTransfers(transferRows, playerIds, clubIds);
        var valuations = SelectValuations(valuationRows, playerIds, clubIds, competitionIds);

        Save(countries);
        Save(competitionEntities);
        Save(stadiums);
        Save(positions);
        Save(clubs);
        Save(players);
        Save(clubCompetitions);
        Save(games);
        Save(transfers);
        Save(valuations);
    }

    public void UpdateMissingPlayerDates()
    {
        var datesByPlayerId = Read<PlayerCsvRow>("players.csv")
            .Where(row => TryInt(row.PlayerId, out _))
            .Select(row => new
            {
                PlayerId = Int(row.PlayerId),
                DateOfBirth = TryDate(row.DateOfBirth, out var dateOfBirth)
                    ? dateOfBirth
                    : (DateOnly?)null,
                ContractExpirationDate = TryDate(row.ContractExpirationDate, out var contractExpirationDate)
                    ? contractExpirationDate
                    : (DateOnly?)null
            })
            .ToDictionary(row => row.PlayerId);

        var players = _context.Players
            .Where(player => player.DateOfBirth == null || player.ContractExpirationDate == null)
            .ToList();

        foreach (var player in players)
        {
            if (!datesByPlayerId.TryGetValue(player.PlayerId, out var dates))
            {
                continue;
            }

            if (player.DateOfBirth is null)
            {
                player.DateOfBirth = dates.DateOfBirth;
            }

            if (player.ContractExpirationDate is null)
            {
                player.ContractExpirationDate = dates.ContractExpirationDate;
            }
        }

        _context.SaveChanges();
    }

    private List<Player> SelectPlayers(
        List<PlayerCsvRow> rows,
        List<TransferCsvRow> transfers,
        List<PlayerValuationCsvRow> valuations,
        HashSet<int> clubIds)
    {
        var playersFromTransfers = transfers
            .Where(x =>
                TryInt(x.PlayerId, out _) &&
                TryInt(x.FromClubId, out var fromClubId) &&
                TryInt(x.ToClubId, out var toClubId) &&
                clubIds.Contains(fromClubId) &&
                clubIds.Contains(toClubId) &&
                fromClubId != toClubId)
            .Select(x => Int(x.PlayerId));

        var playersFromValuations = valuations
            .Where(x =>
                TryInt(x.PlayerId, out _) &&
                TryInt(x.CurrentClubId, out var clubId) &&
                clubIds.Contains(clubId) &&
                ImportSelection.CompetitionIds.Contains(x.CompetitionId ?? "") &&
                TryDate(x.Date, out var valuationDate) &&
                valuationDate >= ImportSelection.MinimumValuationDate)
            .Select(x => Int(x.PlayerId));

        var referencedWithoutClub = playersFromTransfers
            .Concat(playersFromValuations)
            .ToHashSet();

        return rows
            .Where(x =>
                TryInt(x.PlayerId, out _) &&
                ((TryInt(x.CurrentClubId, out var clubId) && clubIds.Contains(clubId)) ||
                 (string.IsNullOrWhiteSpace(x.CurrentClubId) && referencedWithoutClub.Contains(Int(x.PlayerId)))))
            .Select(x => new Player
            {
                PlayerId = Int(x.PlayerId),
                FirstName = NullIfWhiteSpace(x.FirstName),
                LastName = NullIfWhiteSpace(x.LastName),
                CurrentClubId = TryInt(x.CurrentClubId, out var clubId) ? clubId : null,
                PositionName = NullIfWhiteSpace(x.Position),
                SubPosition = NullIfWhiteSpace(x.SubPosition),
                Foot = NullIfWhiteSpace(x.Foot),
                HeightInCm = NullableInt(x.HeightInCm),
                DateOfBirth = TryDate(x.DateOfBirth, out var birthDate) ? birthDate : null,
                ContractExpirationDate = TryDate(x.ContractExpirationDate, out var contractExpirationDate)
                    ? contractExpirationDate
                    : null,
                AgentName = NullIfWhiteSpace(x.AgentName)
            })
            .GroupBy(x => x.PlayerId)
            .Select(x => x.First())
            .ToList();
    }

    private List<Game> SelectGames(List<GameCsvRow> rows, HashSet<int> clubIds)
    {
        return rows
            .Where(x =>
                ImportSelection.CompetitionIds.Contains(x.CompetitionId ?? "") &&
                TryInt(x.GameId, out _) &&
                TryInt(x.Season, out _) &&
                TryInt(x.HomeClubId, out var homeClubId) &&
                TryInt(x.AwayClubId, out var awayClubId) &&
                clubIds.Contains(homeClubId) &&
                clubIds.Contains(awayClubId) &&
                homeClubId != awayClubId)
            .Select(x => new Game
            {
                GameId = Int(x.GameId),
                CompetitionId = x.CompetitionId!,
                Season = Int(x.Season),
                Round = NullIfWhiteSpace(x.Round),
                GameDate = TryDate(x.Date, out var gameDate) ? gameDate : null,
                HomeClubId = Int(x.HomeClubId),
                AwayClubId = Int(x.AwayClubId),
                HomeClubPosition = NullableInt(x.HomeClubPosition),
                AwayClubPosition = NullableInt(x.AwayClubPosition),
                StadiumName = NullIfWhiteSpace(x.Stadium)
            })
            .GroupBy(x => x.GameId)
            .Select(x => x.First())
            .ToList();
    }

    private static List<Stadium> CreateStadiums(List<ClubCsvRow> clubs, List<Game> games)
    {
        var result = new Dictionary<string, int?>(StringComparer.Ordinal);

        foreach (var club in clubs.Where(x => !string.IsNullOrWhiteSpace(x.StadiumName)))
        {
            result.TryAdd(
                club.StadiumName!.Trim(),
                NullableInt(club.StadiumSeats));
        }

        foreach (var game in games.Where(x => !string.IsNullOrWhiteSpace(x.StadiumName)))
        {
            result.TryAdd(game.StadiumName!, null);
        }

        return result
            .Select(x => new Stadium
            {
                StadiumName = x.Key,
                Seats = x.Value
            })
            .ToList();
    }

    private static List<Transfer> SelectTransfers(
        List<TransferCsvRow> rows,
        HashSet<int> playerIds,
        HashSet<int> clubIds)
    {
        return rows
            .Where(x =>
                TryInt(x.PlayerId, out var playerId) &&
                TryInt(x.FromClubId, out var fromClubId) &&
                TryInt(x.ToClubId, out var toClubId) &&
                TryDate(x.TransferDate, out _) &&
                playerIds.Contains(playerId) &&
                clubIds.Contains(fromClubId) &&
                clubIds.Contains(toClubId) &&
                fromClubId != toClubId)
            .Select(x => new Transfer
            {
                PlayerId = Int(x.PlayerId),
                TransferDate = Date(x.TransferDate),
                TransferSeason = NullIfWhiteSpace(x.TransferSeason),
                FromClubId = Int(x.FromClubId),
                ToClubId = Int(x.ToClubId),
                TransferFee = TryDecimal(x.TransferFee, out var transferFee) ? transferFee : null
            })
            .GroupBy(x => new
            {
                x.PlayerId,
                x.TransferDate,
                x.FromClubId,
                x.ToClubId
            })
            .Select(x => x.First())
            .ToList();
    }

    private static List<PlayerValuation> SelectValuations(
        List<PlayerValuationCsvRow> rows,
        HashSet<int> playerIds,
        HashSet<int> clubIds,
        HashSet<string> competitionIds)
    {
        return rows
            .Where(x =>
                TryInt(x.PlayerId, out var playerId) &&
                TryInt(x.CurrentClubId, out var clubId) &&
                TryDate(x.Date, out var valuationDate) &&
                TryDecimal(x.MarketValueInEur, out _) &&
                playerIds.Contains(playerId) &&
                clubIds.Contains(clubId) &&
                competitionIds.Contains(x.CompetitionId ?? "") &&
                valuationDate >= ImportSelection.MinimumValuationDate)
            .Select(x => new PlayerValuation
            {
                PlayerId = Int(x.PlayerId),
                ValuationDate = Date(x.Date),
                ClubId = Int(x.CurrentClubId),
                CompetitionId = x.CompetitionId!,
                MarketValueInEur = Decimal(x.MarketValueInEur)
            })
            .GroupBy(x => new
            {
                x.PlayerId,
                x.ValuationDate
            })
            .Select(x => x.First())
            .ToList();
    }

    private List<T> Read<T>(string fileName)
    {
        using var reader = new StreamReader(
            Path.Combine(_sourceDataPath, fileName),
            new UTF8Encoding(false));

        using var csv = new CsvReader(
            reader,
            new CsvConfiguration(CultureInfo.InvariantCulture)
            {
                PrepareHeaderForMatch = args => args.Header.Trim()
            });

        return csv
            .GetRecords<T>()
            .ToList();
    }

    private void Save<T>(IEnumerable<T> entities) where T : class
    {
        foreach (var batch in entities.Chunk(BatchSize))
        {
            _context.Set<T>().AddRange(batch);
            _context.SaveChanges();
            _context.ChangeTracker.Clear();
        }

        _context.ChangeTracker.Clear();
    }

    private static string? NullIfWhiteSpace(string? value)
    {
        return string.IsNullOrWhiteSpace(value) ? null : value.Trim();
    }

    private static bool TryInt(string? value, out int result)
    {
        return int.TryParse(
            value,
            NumberStyles.Integer,
            CultureInfo.InvariantCulture,
            out result);
    }

    private static int Int(string? value)
    {
        return int.Parse(value!, CultureInfo.InvariantCulture);
    }

    private static int? NullableInt(string? value)
    {
        return TryInt(value, out var result) ? result : null;
    }

    private static bool TryDecimal(string? value, out decimal result)
    {
        return decimal.TryParse(
            value,
            NumberStyles.Number,
            CultureInfo.InvariantCulture,
            out result);
    }

    private static decimal Decimal(string? value)
    {
        return decimal.Parse(
            value!,
            NumberStyles.Number,
            CultureInfo.InvariantCulture);
    }

    private static bool TryDate(string? value, out DateOnly result)
    {
        if (DateTime.TryParseExact(
            value,
            DateFormats,
            CultureInfo.InvariantCulture,
            DateTimeStyles.AllowWhiteSpaces,
            out var dateTime))
        {
            result = DateOnly.FromDateTime(dateTime);
            return true;
        }

        result = default;
        return false;
    }

    private static DateOnly Date(string? value)
    {
        TryDate(value, out var result);
        return result;
    }
}
