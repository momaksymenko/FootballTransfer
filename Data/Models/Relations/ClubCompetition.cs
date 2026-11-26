using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using Data.Models.Entities;

namespace Data.Models.Relations;

[Table("ClubCompetitions")]
public class ClubCompetition
{
    [Key, ForeignKey(nameof(Club))]
    public int ClubId { get; set; }

    [Key, StringLength(30), ForeignKey(nameof(Competition))]
    public string CompetitionId { get; set; } = null!;

    public Club Club { get; set; } = null!;
    public Competition Competition { get; set; } = null!;
}
