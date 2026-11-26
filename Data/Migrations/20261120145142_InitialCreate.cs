using System;
using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace Data.Migrations
{
    /// <inheritdoc />
    public partial class InitialCreate : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.CreateTable(
                name: "Countries",
                columns: table => new
                {
                    CountryName = table.Column<string>(type: "varchar(100)", maxLength: 100, nullable: false),
                    Confederation = table.Column<string>(type: "varchar(50)", maxLength: 50, nullable: true)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_Countries", x => x.CountryName);
                });

            migrationBuilder.CreateTable(
                name: "Positions",
                columns: table => new
                {
                    PositionName = table.Column<string>(type: "varchar(50)", maxLength: 50, nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_Positions", x => x.PositionName);
                });

            migrationBuilder.CreateTable(
                name: "Stadiums",
                columns: table => new
                {
                    StadiumName = table.Column<string>(type: "varchar(150)", maxLength: 150, nullable: false),
                    Seats = table.Column<int>(type: "int", nullable: true)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_Stadiums", x => x.StadiumName);
                    table.CheckConstraint("CK_Stadiums_Seats", "[Seats] IS NULL OR [Seats] >= 0");
                });

            migrationBuilder.CreateTable(
                name: "Competitions",
                columns: table => new
                {
                    CompetitionId = table.Column<string>(type: "varchar(30)", maxLength: 30, nullable: false),
                    CompetitionCode = table.Column<string>(type: "varchar(30)", maxLength: 30, nullable: true),
                    Name = table.Column<string>(type: "varchar(150)", maxLength: 150, nullable: false),
                    Type = table.Column<string>(type: "varchar(50)", maxLength: 50, nullable: true),
                    SubType = table.Column<string>(type: "varchar(50)", maxLength: 50, nullable: true),
                    CountryName = table.Column<string>(type: "varchar(100)", maxLength: 100, nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_Competitions", x => x.CompetitionId);
                    table.ForeignKey(
                        name: "FK_Competitions_Countries_CountryName",
                        column: x => x.CountryName,
                        principalTable: "Countries",
                        principalColumn: "CountryName",
                        onDelete: ReferentialAction.Restrict);
                });

            migrationBuilder.CreateTable(
                name: "Clubs",
                columns: table => new
                {
                    ClubId = table.Column<int>(type: "int", nullable: false),
                    ClubCode = table.Column<string>(type: "varchar(50)", maxLength: 50, nullable: true),
                    Name = table.Column<string>(type: "varchar(150)", maxLength: 150, nullable: false),
                    StadiumName = table.Column<string>(type: "varchar(150)", maxLength: 150, nullable: true),
                    CoachName = table.Column<string>(type: "varchar(150)", maxLength: 150, nullable: true)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_Clubs", x => x.ClubId);
                    table.ForeignKey(
                        name: "FK_Clubs_Stadiums_StadiumName",
                        column: x => x.StadiumName,
                        principalTable: "Stadiums",
                        principalColumn: "StadiumName",
                        onDelete: ReferentialAction.Restrict);
                });

            migrationBuilder.CreateTable(
                name: "ClubCompetitions",
                columns: table => new
                {
                    ClubId = table.Column<int>(type: "int", nullable: false),
                    CompetitionId = table.Column<string>(type: "varchar(30)", maxLength: 30, nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_ClubCompetitions", x => new { x.ClubId, x.CompetitionId });
                    table.ForeignKey(
                        name: "FK_ClubCompetitions_Clubs_ClubId",
                        column: x => x.ClubId,
                        principalTable: "Clubs",
                        principalColumn: "ClubId",
                        onDelete: ReferentialAction.Restrict);
                    table.ForeignKey(
                        name: "FK_ClubCompetitions_Competitions_CompetitionId",
                        column: x => x.CompetitionId,
                        principalTable: "Competitions",
                        principalColumn: "CompetitionId",
                        onDelete: ReferentialAction.Restrict);
                });

            migrationBuilder.CreateTable(
                name: "Games",
                columns: table => new
                {
                    GameId = table.Column<int>(type: "int", nullable: false),
                    CompetitionId = table.Column<string>(type: "varchar(30)", maxLength: 30, nullable: false),
                    Season = table.Column<int>(type: "int", nullable: false),
                    Round = table.Column<string>(type: "varchar(100)", maxLength: 100, nullable: true),
                    GameDate = table.Column<DateOnly>(type: "date", nullable: true),
                    HomeClubId = table.Column<int>(type: "int", nullable: false),
                    AwayClubId = table.Column<int>(type: "int", nullable: false),
                    HomeClubPosition = table.Column<int>(type: "int", nullable: true),
                    AwayClubPosition = table.Column<int>(type: "int", nullable: true),
                    StadiumName = table.Column<string>(type: "varchar(150)", maxLength: 150, nullable: true)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_Games", x => x.GameId);
                    table.CheckConstraint("CK_Games_AwayClubPosition", "[AwayClubPosition] IS NULL OR [AwayClubPosition] > 0");
                    table.CheckConstraint("CK_Games_DifferentClubs", "[HomeClubId] <> [AwayClubId]");
                    table.CheckConstraint("CK_Games_HomeClubPosition", "[HomeClubPosition] IS NULL OR [HomeClubPosition] > 0");
                    table.ForeignKey(
                        name: "FK_Games_Clubs_AwayClubId",
                        column: x => x.AwayClubId,
                        principalTable: "Clubs",
                        principalColumn: "ClubId",
                        onDelete: ReferentialAction.Restrict);
                    table.ForeignKey(
                        name: "FK_Games_Clubs_HomeClubId",
                        column: x => x.HomeClubId,
                        principalTable: "Clubs",
                        principalColumn: "ClubId",
                        onDelete: ReferentialAction.Restrict);
                    table.ForeignKey(
                        name: "FK_Games_Competitions_CompetitionId",
                        column: x => x.CompetitionId,
                        principalTable: "Competitions",
                        principalColumn: "CompetitionId",
                        onDelete: ReferentialAction.Restrict);
                    table.ForeignKey(
                        name: "FK_Games_Stadiums_StadiumName",
                        column: x => x.StadiumName,
                        principalTable: "Stadiums",
                        principalColumn: "StadiumName",
                        onDelete: ReferentialAction.Restrict);
                });

            migrationBuilder.CreateTable(
                name: "Players",
                columns: table => new
                {
                    PlayerId = table.Column<int>(type: "int", nullable: false),
                    FirstName = table.Column<string>(type: "varchar(100)", maxLength: 100, nullable: true),
                    LastName = table.Column<string>(type: "varchar(100)", maxLength: 100, nullable: true),
                    CurrentClubId = table.Column<int>(type: "int", nullable: true),
                    PositionName = table.Column<string>(type: "varchar(50)", maxLength: 50, nullable: true),
                    SubPosition = table.Column<string>(type: "varchar(100)", maxLength: 100, nullable: true),
                    Foot = table.Column<string>(type: "varchar(20)", maxLength: 20, nullable: true),
                    HeightInCm = table.Column<int>(type: "int", nullable: true),
                    DateOfBirth = table.Column<DateOnly>(type: "date", nullable: true),
                    AgentName = table.Column<string>(type: "varchar(150)", maxLength: 150, nullable: true),
                    ContractExpirationDate = table.Column<DateOnly>(type: "date", nullable: true)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_Players", x => x.PlayerId);
                    table.CheckConstraint("CK_Players_HeightInCm", "[HeightInCm] IS NULL OR [HeightInCm] > 0");
                    table.ForeignKey(
                        name: "FK_Players_Clubs_CurrentClubId",
                        column: x => x.CurrentClubId,
                        principalTable: "Clubs",
                        principalColumn: "ClubId",
                        onDelete: ReferentialAction.Restrict);
                    table.ForeignKey(
                        name: "FK_Players_Positions_PositionName",
                        column: x => x.PositionName,
                        principalTable: "Positions",
                        principalColumn: "PositionName",
                        onDelete: ReferentialAction.Restrict);
                });

            migrationBuilder.CreateTable(
                name: "PlayerValuations",
                columns: table => new
                {
                    PlayerValuationId = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    PlayerId = table.Column<int>(type: "int", nullable: false),
                    ValuationDate = table.Column<DateOnly>(type: "date", nullable: false),
                    ClubId = table.Column<int>(type: "int", nullable: true),
                    CompetitionId = table.Column<string>(type: "varchar(30)", maxLength: 30, nullable: true),
                    MarketValueInEur = table.Column<decimal>(type: "decimal(15,2)", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_PlayerValuations", x => x.PlayerValuationId);
                    table.CheckConstraint("CK_PlayerValuations_MarketValue", "[MarketValueInEur] >= 0");
                    table.ForeignKey(
                        name: "FK_PlayerValuations_Clubs_ClubId",
                        column: x => x.ClubId,
                        principalTable: "Clubs",
                        principalColumn: "ClubId",
                        onDelete: ReferentialAction.Restrict);
                    table.ForeignKey(
                        name: "FK_PlayerValuations_Competitions_CompetitionId",
                        column: x => x.CompetitionId,
                        principalTable: "Competitions",
                        principalColumn: "CompetitionId",
                        onDelete: ReferentialAction.Restrict);
                    table.ForeignKey(
                        name: "FK_PlayerValuations_Players_PlayerId",
                        column: x => x.PlayerId,
                        principalTable: "Players",
                        principalColumn: "PlayerId",
                        onDelete: ReferentialAction.Restrict);
                });

            migrationBuilder.CreateTable(
                name: "Transfers",
                columns: table => new
                {
                    TransferId = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    PlayerId = table.Column<int>(type: "int", nullable: false),
                    TransferDate = table.Column<DateOnly>(type: "date", nullable: false),
                    FromClubId = table.Column<int>(type: "int", nullable: false),
                    ToClubId = table.Column<int>(type: "int", nullable: false),
                    TransferSeason = table.Column<string>(type: "varchar(20)", maxLength: 20, nullable: true),
                    TransferFee = table.Column<decimal>(type: "decimal(15,2)", nullable: true)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_Transfers", x => x.TransferId);
                    table.CheckConstraint("CK_Transfers_DifferentClubs", "[FromClubId] <> [ToClubId]");
                    table.CheckConstraint("CK_Transfers_TransferFee", "[TransferFee] IS NULL OR [TransferFee] >= 0");
                    table.ForeignKey(
                        name: "FK_Transfers_Clubs_FromClubId",
                        column: x => x.FromClubId,
                        principalTable: "Clubs",
                        principalColumn: "ClubId",
                        onDelete: ReferentialAction.Restrict);
                    table.ForeignKey(
                        name: "FK_Transfers_Clubs_ToClubId",
                        column: x => x.ToClubId,
                        principalTable: "Clubs",
                        principalColumn: "ClubId",
                        onDelete: ReferentialAction.Restrict);
                    table.ForeignKey(
                        name: "FK_Transfers_Players_PlayerId",
                        column: x => x.PlayerId,
                        principalTable: "Players",
                        principalColumn: "PlayerId",
                        onDelete: ReferentialAction.Restrict);
                });

            migrationBuilder.CreateIndex(
                name: "IX_ClubCompetitions_CompetitionId",
                table: "ClubCompetitions",
                column: "CompetitionId");

            migrationBuilder.CreateIndex(
                name: "IX_Clubs_StadiumName",
                table: "Clubs",
                column: "StadiumName");

            migrationBuilder.CreateIndex(
                name: "IX_Competitions_CountryName",
                table: "Competitions",
                column: "CountryName");

            migrationBuilder.CreateIndex(
                name: "IX_Games_AwayClubId",
                table: "Games",
                column: "AwayClubId");

            migrationBuilder.CreateIndex(
                name: "IX_Games_CompetitionId",
                table: "Games",
                column: "CompetitionId");

            migrationBuilder.CreateIndex(
                name: "IX_Games_HomeClubId",
                table: "Games",
                column: "HomeClubId");

            migrationBuilder.CreateIndex(
                name: "IX_Games_StadiumName",
                table: "Games",
                column: "StadiumName");

            migrationBuilder.CreateIndex(
                name: "IX_Players_CurrentClubId",
                table: "Players",
                column: "CurrentClubId");

            migrationBuilder.CreateIndex(
                name: "IX_Players_PositionName",
                table: "Players",
                column: "PositionName");

            migrationBuilder.CreateIndex(
                name: "IX_PlayerValuations_ClubId",
                table: "PlayerValuations",
                column: "ClubId");

            migrationBuilder.CreateIndex(
                name: "IX_PlayerValuations_CompetitionId",
                table: "PlayerValuations",
                column: "CompetitionId");

            migrationBuilder.CreateIndex(
                name: "IX_PlayerValuations_PlayerId_ValuationDate",
                table: "PlayerValuations",
                columns: new[] { "PlayerId", "ValuationDate" },
                unique: true);

            migrationBuilder.CreateIndex(
                name: "IX_Transfers_FromClubId",
                table: "Transfers",
                column: "FromClubId");

            migrationBuilder.CreateIndex(
                name: "IX_Transfers_PlayerId_TransferDate_FromClubId_ToClubId",
                table: "Transfers",
                columns: new[] { "PlayerId", "TransferDate", "FromClubId", "ToClubId" },
                unique: true);

            migrationBuilder.CreateIndex(
                name: "IX_Transfers_ToClubId",
                table: "Transfers",
                column: "ToClubId");
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropTable(
                name: "ClubCompetitions");

            migrationBuilder.DropTable(
                name: "Games");

            migrationBuilder.DropTable(
                name: "PlayerValuations");

            migrationBuilder.DropTable(
                name: "Transfers");

            migrationBuilder.DropTable(
                name: "Competitions");

            migrationBuilder.DropTable(
                name: "Players");

            migrationBuilder.DropTable(
                name: "Countries");

            migrationBuilder.DropTable(
                name: "Clubs");

            migrationBuilder.DropTable(
                name: "Positions");

            migrationBuilder.DropTable(
                name: "Stadiums");
        }
    }
}
