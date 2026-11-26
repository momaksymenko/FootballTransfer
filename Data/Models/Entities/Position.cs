using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace Data.Models.Entities;

[Table("Positions")]
public class Position
{
    [Key, StringLength(50)]
    public string PositionName { get; set; } = null!;

    public ICollection<Player> Players { get; set; } = new List<Player>();
}
