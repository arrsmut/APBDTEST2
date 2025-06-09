using System.ComponentModel.DataAnnotations.Schema;

namespace CodeFirstC.Models;

[Table("Race")]
public class Race
{
    public int RaceId { get; set; }
    public string Name { get; set; }
    public string Location { get; set; }
    public DateTime Date { get; set; }

    public ICollection<TrackRace> TrackRaces { get; set; } = new List<TrackRace>();

}