using System.ComponentModel.DataAnnotations.Schema;

namespace CodeFirstC.Models;

[Table("Track_Race")]
public class TrackRace
{
    public int TrackId { get; set; }
    public int RaceId { get; set; }
    public int Laps { get; set; }
    public int? BestTimeInSeconds { get; set; }

    public virtual Track Track { get; set; }
    public virtual Race Race { get; set; }
    public virtual ICollection<RaceParticipation> Participations { get; set; } = new List<RaceParticipation>();
}