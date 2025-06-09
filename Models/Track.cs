using System.ComponentModel.DataAnnotations.Schema;

namespace CodeFirstC.Models;

[Table("Track")]
public class Track
{
    public int TrackId { get; set; }
    public string Name { get; set; }
    public decimal LengthInKm { get; set; }

    public ICollection<TrackRace> TrackRaces { get; set; } = new List<TrackRace>();
}