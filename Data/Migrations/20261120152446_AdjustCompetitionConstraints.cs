using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace Data.Migrations
{
    /// <inheritdoc />
    public partial class AdjustCompetitionConstraints : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropForeignKey(
                name: "FK_Clubs_Stadiums_StadiumName",
                table: "Clubs");

            migrationBuilder.DropForeignKey(
                name: "FK_Games_Stadiums_StadiumName",
                table: "Games");

            migrationBuilder.DropIndex(
                name: "IX_Clubs_StadiumName",
                table: "Clubs");

            migrationBuilder.DropIndex(
                name: "IX_Games_StadiumName",
                table: "Games");

            migrationBuilder.DropPrimaryKey(
                name: "PK_Stadiums",
                table: "Stadiums");

            migrationBuilder.AlterColumn<string>(
                name: "CompetitionCode",
                table: "Competitions",
                type: "varchar(50)",
                maxLength: 50,
                nullable: true,
                oldClrType: typeof(string),
                oldType: "varchar(30)",
                oldMaxLength: 30,
                oldNullable: true);

            migrationBuilder.AlterColumn<string>(
                name: "CountryName",
                table: "Competitions",
                type: "varchar(100)",
                maxLength: 100,
                nullable: true,
                oldClrType: typeof(string),
                oldType: "varchar(100)",
                oldMaxLength: 100);

            migrationBuilder.AlterColumn<string>(
                name: "StadiumName",
                table: "Clubs",
                type: "varchar(200)",
                maxLength: 200,
                nullable: true,
                oldClrType: typeof(string),
                oldType: "varchar(150)",
                oldMaxLength: 150,
                oldNullable: true);

            migrationBuilder.AlterColumn<string>(
                name: "StadiumName",
                table: "Games",
                type: "varchar(200)",
                maxLength: 200,
                nullable: true,
                oldClrType: typeof(string),
                oldType: "varchar(150)",
                oldMaxLength: 150,
                oldNullable: true);

            migrationBuilder.AlterColumn<string>(
                name: "StadiumName",
                table: "Stadiums",
                type: "varchar(200)",
                maxLength: 200,
                nullable: false,
                oldClrType: typeof(string),
                oldType: "varchar(150)",
                oldMaxLength: 150);

            migrationBuilder.AddPrimaryKey(
                name: "PK_Stadiums",
                table: "Stadiums",
                column: "StadiumName");

            migrationBuilder.CreateIndex(
                name: "IX_Clubs_StadiumName",
                table: "Clubs",
                column: "StadiumName");

            migrationBuilder.CreateIndex(
                name: "IX_Games_StadiumName",
                table: "Games",
                column: "StadiumName");

            migrationBuilder.AddForeignKey(
                name: "FK_Clubs_Stadiums_StadiumName",
                table: "Clubs",
                column: "StadiumName",
                principalTable: "Stadiums",
                principalColumn: "StadiumName",
                onDelete: ReferentialAction.Restrict);

            migrationBuilder.AddForeignKey(
                name: "FK_Games_Stadiums_StadiumName",
                table: "Games",
                column: "StadiumName",
                principalTable: "Stadiums",
                principalColumn: "StadiumName",
                onDelete: ReferentialAction.Restrict);
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropForeignKey(
                name: "FK_Clubs_Stadiums_StadiumName",
                table: "Clubs");

            migrationBuilder.DropForeignKey(
                name: "FK_Games_Stadiums_StadiumName",
                table: "Games");

            migrationBuilder.DropIndex(
                name: "IX_Clubs_StadiumName",
                table: "Clubs");

            migrationBuilder.DropIndex(
                name: "IX_Games_StadiumName",
                table: "Games");

            migrationBuilder.DropPrimaryKey(
                name: "PK_Stadiums",
                table: "Stadiums");

            migrationBuilder.AlterColumn<string>(
                name: "CompetitionCode",
                table: "Competitions",
                type: "varchar(30)",
                maxLength: 30,
                nullable: true,
                oldClrType: typeof(string),
                oldType: "varchar(50)",
                oldMaxLength: 50,
                oldNullable: true);

            migrationBuilder.AlterColumn<string>(
                name: "CountryName",
                table: "Competitions",
                type: "varchar(100)",
                maxLength: 100,
                nullable: false,
                defaultValue: "",
                oldClrType: typeof(string),
                oldType: "varchar(100)",
                oldMaxLength: 100,
                oldNullable: true);

            migrationBuilder.AlterColumn<string>(
                name: "StadiumName",
                table: "Clubs",
                type: "varchar(150)",
                maxLength: 150,
                nullable: true,
                oldClrType: typeof(string),
                oldType: "varchar(200)",
                oldMaxLength: 200,
                oldNullable: true);

            migrationBuilder.AlterColumn<string>(
                name: "StadiumName",
                table: "Games",
                type: "varchar(150)",
                maxLength: 150,
                nullable: true,
                oldClrType: typeof(string),
                oldType: "varchar(200)",
                oldMaxLength: 200,
                oldNullable: true);

            migrationBuilder.AlterColumn<string>(
                name: "StadiumName",
                table: "Stadiums",
                type: "varchar(150)",
                maxLength: 150,
                nullable: false,
                oldClrType: typeof(string),
                oldType: "varchar(200)",
                oldMaxLength: 200);

            migrationBuilder.AddPrimaryKey(
                name: "PK_Stadiums",
                table: "Stadiums",
                column: "StadiumName");

            migrationBuilder.CreateIndex(
                name: "IX_Clubs_StadiumName",
                table: "Clubs",
                column: "StadiumName");

            migrationBuilder.CreateIndex(
                name: "IX_Games_StadiumName",
                table: "Games",
                column: "StadiumName");

            migrationBuilder.AddForeignKey(
                name: "FK_Clubs_Stadiums_StadiumName",
                table: "Clubs",
                column: "StadiumName",
                principalTable: "Stadiums",
                principalColumn: "StadiumName",
                onDelete: ReferentialAction.Restrict);

            migrationBuilder.AddForeignKey(
                name: "FK_Games_Stadiums_StadiumName",
                table: "Games",
                column: "StadiumName",
                principalTable: "Stadiums",
                principalColumn: "StadiumName",
                onDelete: ReferentialAction.Restrict);
        }
    }
}
