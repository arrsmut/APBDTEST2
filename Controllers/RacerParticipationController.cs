

using CodeFirstC.Data;
using CodeFirstC.DTOs;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;

namespace CodeFirstC.Controllers
{
    [ApiController]
    [Route("api/racers/{id}/participations")]
    public class RacerParticipationController : ControllerBase
    {
        private readonly ApplicationDbContext _context;

        public RacerParticipationController(ApplicationDbContext context)
        {
            _context = context;
        }

        [HttpGet]
        public IActionResult GetRacerParticipations(int id)
        {
            var racer = _context.Racers
                .Include(r => r.Participations)
                .ThenInclude(p => p.TrackRace)
                .ThenInclude(tr => tr.Track)
                .Include(r => r.Participations)
                .ThenInclude(p => p.TrackRace)
                .ThenInclude(tr => tr.Race)
                .FirstOrDefault(r => r.RacerId == id);

            if (racer == null) return NotFound();

            var dto = new RacerParticipationDto
            {
                RacerId = racer.RacerId,
                FirstName = racer.FirstName,
                LastName = racer.LastName,
                Participations = racer.Participations
                    .Select(p => new ParticipationDto
                    {
                        Race = new RaceDto
                        {
                            Name = p.TrackRace.Race.Name,
                            Location = p.TrackRace.Race.Location,
                            Date = p.TrackRace.Race.Date
                        },
                        Track = new TrackDto
                        {
                            Name = p.TrackRace.Track.Name,
                            LengthInKm = p.TrackRace.Track.LengthInKm
                        },
                        Laps = p.TrackRace.Laps,
                        FinishTimeInSeconds = p.FinishTimeInSeconds,
                        Position = p.Position
                    }).ToList()
            };

            return Ok(dto);
        }
    }
}