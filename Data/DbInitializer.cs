using CodeFirstC.Models;

namespace CodeFirstC.Data;

public static class DbInitializer
{
    public static void Initialize(ApplicationDbContext context)
    {
        if (context.Racers.Any())
        {
            return;
        }

        var racers = new List<Racer>
        {
            new Racer { FirstName = "Lewis", LastName = "Hamilton" },
            new Racer { FirstName = "Max", LastName = "Verstappen" },
        };
        context.Racers.AddRange(racers);
        context.SaveChanges();

        var races = new List<Race>
        {
            new Race { Name = "British Grand Prix", Location = "Silverstone, UK", Date = new DateTime(2025, 7, 14) },
            new Race { Name = "Monaco Grand Prix", Location = "Monte Carlo, Monaco", Date = new DateTime(2025, 5, 25) }
        };
        context.Races.AddRange(races);
        context.SaveChanges();

        var tracks = new List<Track>
        {
            new Track { Name = "Silverstone Circuit", LengthInKm = 5.89M },
            new Track { Name = "Monaco Circuit", LengthInKm = 3.34M },
        };
        context.Tracks.AddRange(tracks);
        context.SaveChanges();

        var trackRaces = new List<TrackRace>
        {
            new TrackRace
                { TrackId = tracks[0].TrackId, RaceId = races[0].RaceId, Laps = 52, BestTimeInSeconds = null },
            new TrackRace
                { TrackId = tracks[1].TrackId, RaceId = races[1].RaceId, Laps = 100, BestTimeInSeconds = null },
        };
        context.TrackRaces.AddRange(trackRaces);
        context.SaveChanges();

        var participations = new List<RaceParticipation>
        {
            new RaceParticipation
            {
                TrackId = trackRaces[0].TrackId,
                RaceId = trackRaces[0].RaceId,
                RacerId = racers[0].RacerId,
                FinishTimeInSeconds = 5460,
                Position = 1
            },
            new RaceParticipation
            {
                TrackId = trackRaces[1].TrackId,
                RaceId = trackRaces[1].RaceId,
                RacerId = racers[0].RacerId,
                FinishTimeInSeconds = 6300,
                Position = 2
            },
            new RaceParticipation
            {
                TrackId = trackRaces[1].TrackId,
                RaceId = trackRaces[1].RaceId,
                RacerId = racers[1].RacerId,
                FinishTimeInSeconds = 6200,
                Position = 1
            }
        };
        context.RaceParticipations.AddRange(participations);
        context.SaveChanges();

    }
}