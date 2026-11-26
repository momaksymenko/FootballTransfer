using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using Data.Models.Relations;

namespace Data.Models.Entities;

[Table("Competitions")]
public class Competition
{
    [Key, StringLength(30)]
    public string CompetitionId { get; set; } = null!;


    [StringLength(50)]
    public string? CompetitionCode { get; set; }


    [Required, StringLength(150)]
    public string Name { get; set; } = null!;


    [StringLength(50)]
    public string? Type { get; set; }


    [StringLength(50)]
    public string? SubType { get; set; }


    [StringLength(100), ForeignKey(nameof(Country))]
    public string? CountryName { get; set; }

    public Country? Country { get; set; }
    public ICollection<ClubCompetition> ClubCompetitions { get; set; } = new List<ClubCompetition>();
    public ICollection<Game> Games { get; set; } = new List<Game>();
    public ICollection<PlayerValuation> PlayerValuations { get; set; } = new List<PlayerValuation>();
}
