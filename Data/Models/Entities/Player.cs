using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace Data.Models.Entities;

[Table("Players")]
public class Player
{
    [Key, DatabaseGenerated(DatabaseGeneratedOption.None)]
    public int PlayerId { get; set; }

    [StringLength(100)]
    public string? FirstName { get; set; }

    [StringLength(100)]
    public string? LastName { get; set; }

    [ForeignKey(nameof(CurrentClub))]
    public int? CurrentClubId { get; set; }

    [StringLength(50), ForeignKey(nameof(Position))]
    public string? PositionName { get; set; }

    [StringLength(100)]
    public string? SubPosition { get; set; }

    [StringLength(20)]
    public string? Foot { get; set; }

    public int? HeightInCm { get; set; }

    [Column(TypeName = "date")]
    public DateOnly? DateOfBirth { get; set; }

    [StringLength(150)]
    public string? AgentName { get; set; }

    [Column(TypeName = "date")]
    public DateOnly? ContractExpirationDate { get; set; }

    public Club? CurrentClub { get; set; }
    public Position? Position { get; set; }
    public ICollection<Transfer> Transfers { get; set; } = new List<Transfer>();
    public ICollection<PlayerValuation> PlayerValuations { get; set; } = new List<PlayerValuation>();
}
