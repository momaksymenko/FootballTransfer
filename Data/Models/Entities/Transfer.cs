using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace Data.Models.Entities;

[Table("Transfers")]
public class Transfer
{
    [Key, DatabaseGenerated(DatabaseGeneratedOption.Identity)]
    public int TransferId { get; set; }

    [Required, ForeignKey(nameof(Player))]
    public int PlayerId { get; set; }

    [Required, Column(TypeName = "date")]
    public DateOnly TransferDate { get; set; }

    [Required, ForeignKey(nameof(FromClub))]
    public int FromClubId { get; set; }

    [Required, ForeignKey(nameof(ToClub))]
    public int ToClubId { get; set; }

    [StringLength(20)]
    public string? TransferSeason { get; set; }

    [Column(TypeName = "decimal(15,2)")]
    public decimal? TransferFee { get; set; }

    public Player Player { get; set; } = null!;
    public Club FromClub { get; set; } = null!;
    public Club ToClub { get; set; } = null!;
}
