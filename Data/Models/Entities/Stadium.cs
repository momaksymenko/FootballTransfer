using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace Data.Models.Entities;

[Table("Stadiums")]
public class Stadium
{
    [Key, StringLength(200)]
    public string StadiumName { get; set; } = null!;

    public int? Seats { get; set; }

    public ICollection<Club> Clubs { get; set; } = new List<Club>();
    public ICollection<Game> Games { get; set; } = new List<Game>();
}
