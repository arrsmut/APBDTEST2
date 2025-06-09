using System.ComponentModel.DataAnnotations.Schema;

namespace CodeFirstC.Models;
[Table("Racer")]
public class Racer
{
    public int RacerId { get; set; }
    public string FirstName { get; set; }
    public string LastName { get; set; }

    public virtual ICollection<RaceParticipation> Participations { get; set; } = new List<RaceParticipation>();

}