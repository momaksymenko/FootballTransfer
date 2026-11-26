using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace Data.Models.Entities;

[Table("Countries")]
public class Country
{
    [Key, StringLength(100)]
    public string CountryName { get; set; } = null!;

    [StringLength(50)]
    public string? Confederation { get; set; }

    public ICollection<Competition> Competitions { get; set; } = new List<Competition>();
}
