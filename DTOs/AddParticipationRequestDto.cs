namespace CodeFirstC.DTOs;

public class AddParticipationRequestDto
{
    public string RaceName { get; set; }
    public string TrackName { get; set; }
    public List<ParticipantDto> Participants { get; set; } = new();
}

public class ParticipantDto
{
    public int RacerId { get; set; }
    public int Position { get; set; }
    public int FinishTimeInSeconds { get; set; }
}