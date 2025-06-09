using System.ComponentModel.DataAnnotations.Schema;

namespace CodeFirstC.Models;

[Table("Race_Participation")]
public class RaceParticipation
{
    public int TrackId { get; set; }
    public int RaceId { get; set; }
    public int RacerId { get; set; }
    public int FinishTimeInSeconds { get; set; }
    public int Position { get; set; }

    public virtual TrackRace TrackRace { get; set; }
    public virtual Racer Racer { get; set; }
}