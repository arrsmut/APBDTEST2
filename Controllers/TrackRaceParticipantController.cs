using CodeFirstC.Data;
using CodeFirstC.DTOs;
using CodeFirstC.Models;
using Microsoft.AspNetCore.Mvc;


namespace CodeFirstC.Controllers
{
    [ApiController]
    [Route("api/track-races/participants")]
    public class TrackRaceParticipantController : ControllerBase
    {
        private readonly ApplicationDbContext _context;

        public TrackRaceParticipantController(ApplicationDbContext context)
        {
            _context = context;
        }

        [HttpPost]
public IActionResult AddParticipants([FromBody] AddParticipationRequestDto request)
{
    if (!ModelState.IsValid)
    {
        return BadRequest(ModelState);
    }

    var race = _context.Races.FirstOrDefault(r => r.Name == request.RaceName);
    if (race == null)
    {
        return NotFound($"Race '{request.RaceName}' not found.");
    }

    var track = _context.Tracks.FirstOrDefault(t => t.Name == request.TrackName);
    if (track == null)
    {
        return NotFound($"Track '{request.TrackName}' not found.");
    }

    var trackRace = _context.TrackRaces
        .FirstOrDefault(tr => tr.TrackId == track.TrackId && tr.RaceId == race.RaceId);

    if (trackRace == null)
    {
        trackRace = new TrackRace
        {
            TrackId = track.TrackId,
            RaceId = race.RaceId,
            Laps = 0,
            BestTimeInSeconds = null
        };
        _context.TrackRaces.Add(trackRace);
        _context.SaveChanges();
    }

    foreach (var participant in request.Participants)
    {
        var racer = _context.Racers.FirstOrDefault(r => r.RacerId == participant.RacerId);
        if (racer == null)
        {
            return NotFound($"Racer ID {participant.RacerId} not found.");
        }

        bool exists = _context.RaceParticipations.Any(rp =>
            rp.TrackId == trackRace.TrackId &&
            rp.RaceId == trackRace.RaceId &&
            rp.RacerId == participant.RacerId);

        if (exists)
        {
            return BadRequest($"Participation for Racer ID {participant.RacerId} already exists.");
        }

        var participation = new RaceParticipation
        {
            TrackId = trackRace.TrackId,
            RaceId = trackRace.RaceId,
            RacerId = participant.RacerId,
            FinishTimeInSeconds = participant.FinishTimeInSeconds,
            Position = participant.Position
        };

        if (!trackRace.BestTimeInSeconds.HasValue || 
            participant.FinishTimeInSeconds < trackRace.BestTimeInSeconds.Value)
        {
            trackRace.BestTimeInSeconds = participant.FinishTimeInSeconds;
        }

        _context.RaceParticipations.Add(participation);
    }

    try
    {
        _context.SaveChanges();
        return Ok("Participants added successfully.");
    }
    catch (Exception ex)
    {
        return StatusCode(500, $"Internal server error: {ex.Message}");
    }
}
    }
}