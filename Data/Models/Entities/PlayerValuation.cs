using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace Data.Models.Entities;

[Table("PlayerValuations")]
public class PlayerValuation
{
    [Key, DatabaseGenerated(DatabaseGeneratedOption.Identity)]
    public int PlayerValuationId { get; set; }

    [Required, ForeignKey(nameof(Player))]
    public int PlayerId { get; set; }

    [Required, Column(TypeName = "date")]
    public DateOnly ValuationDate { get; set; }

    [ForeignKey(nameof(Club))]
    public int? ClubId { get; set; }

    [StringLength(30), ForeignKey(nameof(Competition))]
    public string? CompetitionId { get; set; }

    [Required, Column(TypeName = "decimal(15,2)")]
    public decimal MarketValueInEur { get; set; }

    public Player Player { get; set; } = null!;
    public Club? Club { get; set; }
    public Competition? Competition { get; set; }
}
