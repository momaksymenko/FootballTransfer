using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace Data.Models.Entities;

[Table("Games")]
public class Game
{
    [Key, DatabaseGenerated(DatabaseGeneratedOption.None)]
    public int GameId { get; set; }

    [Required, StringLength(30), ForeignKey(nameof(Competition))]
    public string CompetitionId { get; set; } = null!;

    [Required]
    public int Season { get; set; }

    [StringLength(100)]
    public string? Round { get; set; }

    [Column(TypeName = "date")]
    public DateOnly? GameDate { get; set; }

    [Required, ForeignKey(nameof(HomeClub))]
    public int HomeClubId { get; set; }

    [Required, ForeignKey(nameof(AwayClub))]
    public int AwayClubId { get; set; }

    public int? HomeClubPosition { get; set; }
    public int? AwayClubPosition { get; set; }

    [StringLength(200), ForeignKey(nameof(Stadium))]
    public string? StadiumName { get; set; }

    public Competition Competition { get; set; } = null!;
    public Club HomeClub { get; set; } = null!;
    public Club AwayClub { get; set; } = null!;
    public Stadium? Stadium { get; set; }
}
