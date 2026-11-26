using Data.Models.Entities;
using Data.Models.Relations;
using Microsoft.EntityFrameworkCore;

namespace Data.Context;

public class FootballTransferDbContext : DbContext
{
    public FootballTransferDbContext()
    {
    }

    public FootballTransferDbContext(DbContextOptions<FootballTransferDbContext> options)
        : base(options)
    {
    }

    public DbSet<Country> Countries { get; set; }
    public DbSet<Competition> Competitions { get; set; }
    public DbSet<Stadium> Stadiums { get; set; }
    public DbSet<Position> Positions { get; set; }
    public DbSet<Club> Clubs { get; set; }
    public DbSet<Player> Players { get; set; }
    public DbSet<ClubCompetition> ClubCompetitions { get; set; }
    public DbSet<Game> Games { get; set; }
    public DbSet<Transfer> Transfers { get; set; }
    public DbSet<PlayerValuation> PlayerValuations { get; set; }

    protected override void OnConfiguring(DbContextOptionsBuilder optionsBuilder)
    {
        if (!optionsBuilder.IsConfigured)
        {
            var connectionString = "Server=localhost\\SQLEXPRESS01;Database=FootballTransferDb;Trusted_Connection=True;TrustServerCertificate=True;";
            optionsBuilder.UseSqlServer(connectionString);
        }
        base.OnConfiguring(optionsBuilder);
    }

    protected override void OnModelCreating(ModelBuilder modelBuilder)
    {
        modelBuilder.Entity<Country>(entity =>
        {
            entity.HasKey(c => c.CountryName);
            entity.Property(c => c.CountryName).HasColumnType("varchar(100)");
            entity.Property(c => c.Confederation).HasColumnType("varchar(50)");
        });

        modelBuilder.Entity<Competition>(entity =>
        {
            entity.HasKey(c => c.CompetitionId);
            entity.Property(c => c.CompetitionId).HasColumnType("varchar(30)");
            entity.Property(c => c.CompetitionCode).HasColumnType("varchar(50)");
            entity.Property(c => c.Name).HasColumnType("varchar(150)").IsRequired();
            entity.Property(c => c.Type).HasColumnType("varchar(50)");
            entity.Property(c => c.SubType).HasColumnType("varchar(50)");
            entity.Property(c => c.CountryName).HasColumnType("varchar(100)");
            entity.HasOne(c => c.Country).WithMany(c => c.Competitions).HasForeignKey(c => c.CountryName).OnDelete(DeleteBehavior.Restrict);
        });

        modelBuilder.Entity<Stadium>(entity =>
        {
            entity.HasKey(s => s.StadiumName);
            entity.Property(s => s.StadiumName).HasColumnType("varchar(200)");
            entity.Property(s => s.Seats).HasColumnType("int");
            entity.ToTable(table => table.HasCheckConstraint("CK_Stadiums_Seats", "[Seats] IS NULL OR [Seats] >= 0"));
        });

        modelBuilder.Entity<Position>(entity =>
        {
            entity.HasKey(p => p.PositionName);
            entity.Property(p => p.PositionName).HasColumnType("varchar(50)");
        });

        modelBuilder.Entity<Club>(entity =>
        {
            entity.HasKey(c => c.ClubId);
            entity.Property(c => c.ClubId).HasColumnType("int").ValueGeneratedNever();
            entity.Property(c => c.ClubCode).HasColumnType("varchar(50)");
            entity.Property(c => c.Name).HasColumnType("varchar(150)").IsRequired();
            entity.Property(c => c.StadiumName).HasColumnType("varchar(200)");
            entity.Property(c => c.CoachName).HasColumnType("varchar(150)");
            entity.HasOne(c => c.Stadium).WithMany(s => s.Clubs).HasForeignKey(c => c.StadiumName).OnDelete(DeleteBehavior.Restrict);
        });

        modelBuilder.Entity<Player>(entity =>
        {
            entity.HasKey(p => p.PlayerId);
            entity.Property(p => p.PlayerId).HasColumnType("int").ValueGeneratedNever();
            entity.Property(p => p.FirstName).HasColumnType("varchar(100)");
            entity.Property(p => p.LastName).HasColumnType("varchar(100)");
            entity.Property(p => p.CurrentClubId).HasColumnType("int");
            entity.Property(p => p.PositionName).HasColumnType("varchar(50)");
            entity.Property(p => p.SubPosition).HasColumnType("varchar(100)");
            entity.Property(p => p.Foot).HasColumnType("varchar(20)");
            entity.Property(p => p.HeightInCm).HasColumnType("int");
            entity.Property(p => p.DateOfBirth).HasColumnType("date");
            entity.Property(p => p.AgentName).HasColumnType("varchar(150)");
            entity.Property(p => p.ContractExpirationDate).HasColumnType("date");
            entity.ToTable(table => table.HasCheckConstraint("CK_Players_HeightInCm", "[HeightInCm] IS NULL OR [HeightInCm] > 0"));
            entity.HasOne(p => p.CurrentClub).WithMany(c => c.CurrentPlayers).HasForeignKey(p => p.CurrentClubId).OnDelete(DeleteBehavior.Restrict);
            entity.HasOne(p => p.Position).WithMany(p => p.Players).HasForeignKey(p => p.PositionName).OnDelete(DeleteBehavior.Restrict);
        });

        modelBuilder.Entity<ClubCompetition>(entity =>
        {
            entity.HasKey(cc => new { cc.ClubId, cc.CompetitionId });
            entity.Property(cc => cc.ClubId).HasColumnType("int");
            entity.Property(cc => cc.CompetitionId).HasColumnType("varchar(30)");
            entity.HasOne(cc => cc.Club).WithMany(c => c.ClubCompetitions).HasForeignKey(cc => cc.ClubId).OnDelete(DeleteBehavior.Restrict);
            entity.HasOne(cc => cc.Competition).WithMany(c => c.ClubCompetitions).HasForeignKey(cc => cc.CompetitionId).OnDelete(DeleteBehavior.Restrict);
        });

        modelBuilder.Entity<Game>(entity =>
        {
            entity.HasKey(g => g.GameId);
            entity.Property(g => g.GameId).HasColumnType("int").ValueGeneratedNever();
            entity.Property(g => g.CompetitionId).HasColumnType("varchar(30)").IsRequired();
            entity.Property(g => g.Season).HasColumnType("int").IsRequired();
            entity.Property(g => g.Round).HasColumnType("varchar(100)");
            entity.Property(g => g.GameDate).HasColumnType("date");
            entity.Property(g => g.HomeClubId).HasColumnType("int").IsRequired();
            entity.Property(g => g.AwayClubId).HasColumnType("int").IsRequired();
            entity.Property(g => g.HomeClubPosition).HasColumnType("int");
            entity.Property(g => g.AwayClubPosition).HasColumnType("int");
            entity.Property(g => g.StadiumName).HasColumnType("varchar(200)");
            entity.ToTable(table =>
            {
                table.HasCheckConstraint("CK_Games_DifferentClubs", "[HomeClubId] <> [AwayClubId]");
                table.HasCheckConstraint("CK_Games_HomeClubPosition", "[HomeClubPosition] IS NULL OR [HomeClubPosition] > 0");
                table.HasCheckConstraint("CK_Games_AwayClubPosition", "[AwayClubPosition] IS NULL OR [AwayClubPosition] > 0");
            });
            entity.HasOne(g => g.Competition).WithMany(c => c.Games).HasForeignKey(g => g.CompetitionId).OnDelete(DeleteBehavior.Restrict);
            entity.HasOne(g => g.HomeClub).WithMany(c => c.HomeGames).HasForeignKey(g => g.HomeClubId).OnDelete(DeleteBehavior.Restrict);
            entity.HasOne(g => g.AwayClub).WithMany(c => c.AwayGames).HasForeignKey(g => g.AwayClubId).OnDelete(DeleteBehavior.Restrict);
            entity.HasOne(g => g.Stadium).WithMany(s => s.Games).HasForeignKey(g => g.StadiumName).OnDelete(DeleteBehavior.Restrict);
        });

        modelBuilder.Entity<Transfer>(entity =>
        {
            entity.HasKey(t => t.TransferId);
            entity.Property(t => t.TransferId).HasColumnType("int").ValueGeneratedOnAdd();
            entity.Property(t => t.PlayerId).HasColumnType("int").IsRequired();
            entity.Property(t => t.TransferDate).HasColumnType("date").IsRequired();
            entity.Property(t => t.FromClubId).HasColumnType("int").IsRequired();
            entity.Property(t => t.ToClubId).HasColumnType("int").IsRequired();
            entity.Property(t => t.TransferSeason).HasColumnType("varchar(20)");
            entity.Property(t => t.TransferFee).HasColumnType("decimal(15,2)");
            entity.HasIndex(t => new { t.PlayerId, t.TransferDate, t.FromClubId, t.ToClubId }).IsUnique();
            entity.ToTable(table =>
            {
                table.HasCheckConstraint("CK_Transfers_DifferentClubs", "[FromClubId] <> [ToClubId]");
                table.HasCheckConstraint("CK_Transfers_TransferFee", "[TransferFee] IS NULL OR [TransferFee] >= 0");
            });
            entity.HasOne(t => t.Player).WithMany(p => p.Transfers).HasForeignKey(t => t.PlayerId).OnDelete(DeleteBehavior.Restrict);
            entity.HasOne(t => t.FromClub).WithMany(c => c.TransfersFrom).HasForeignKey(t => t.FromClubId).OnDelete(DeleteBehavior.Restrict);
            entity.HasOne(t => t.ToClub).WithMany(c => c.TransfersTo).HasForeignKey(t => t.ToClubId).OnDelete(DeleteBehavior.Restrict);
        });

        modelBuilder.Entity<PlayerValuation>(entity =>
        {
            entity.HasKey(pv => pv.PlayerValuationId);
            entity.Property(pv => pv.PlayerValuationId).HasColumnType("int").ValueGeneratedOnAdd();
            entity.Property(pv => pv.PlayerId).HasColumnType("int").IsRequired();
            entity.Property(pv => pv.ValuationDate).HasColumnType("date").IsRequired();
            entity.Property(pv => pv.ClubId).HasColumnType("int");
            entity.Property(pv => pv.CompetitionId).HasColumnType("varchar(30)");
            entity.Property(pv => pv.MarketValueInEur).HasColumnType("decimal(15,2)").IsRequired();
            entity.HasIndex(pv => new { pv.PlayerId, pv.ValuationDate }).IsUnique();
            entity.ToTable(table => table.HasCheckConstraint("CK_PlayerValuations_MarketValue", "[MarketValueInEur] >= 0"));
            entity.HasOne(pv => pv.Player).WithMany(p => p.PlayerValuations).HasForeignKey(pv => pv.PlayerId).OnDelete(DeleteBehavior.Restrict);
            entity.HasOne(pv => pv.Club).WithMany(c => c.PlayerValuations).HasForeignKey(pv => pv.ClubId).OnDelete(DeleteBehavior.Restrict);
            entity.HasOne(pv => pv.Competition).WithMany(c => c.PlayerValuations).HasForeignKey(pv => pv.CompetitionId).OnDelete(DeleteBehavior.Restrict);
        });

        base.OnModelCreating(modelBuilder);
    }
}
