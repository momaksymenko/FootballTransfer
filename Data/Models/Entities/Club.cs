using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using Data.Models.Relations;

namespace Data.Models.Entities;

[Table("Clubs")]
public class Club
{
    [Key, DatabaseGenerated(DatabaseGeneratedOption.None)]
    public int ClubId { get; set; }


    [StringLength(50)]
    public string? ClubCode { get; set; }


    [Required, StringLength(150)]
    public string Name { get; set; } = null!;


    [StringLength(200), ForeignKey(nameof(Stadium))]
    public string? StadiumName { get; set; }


    [StringLength(150)]
    public string? CoachName { get; set; }

    public Stadium? Stadium { get; set; }
    public ICollection<Player> CurrentPlayers { get; set; } = new List<Player>();
    public ICollection<ClubCompetition> ClubCompetitions { get; set; } = new List<ClubCompetition>();
    public ICollection<Game> HomeGames { get; set; } = new List<Game>();
    public ICollection<Game> AwayGames { get; set; } = new List<Game>();
    public ICollection<Transfer> TransfersFrom { get; set; } = new List<Transfer>();
    public ICollection<Transfer> TransfersTo { get; set; } = new List<Transfer>();
    public ICollection<PlayerValuation> PlayerValuations { get; set; } = new List<PlayerValuation>();
}
