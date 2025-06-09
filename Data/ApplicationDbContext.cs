using CodeFirstC.Models;
using Microsoft.EntityFrameworkCore;

namespace CodeFirstC.Data;

public class ApplicationDbContext : DbContext
{
    public ApplicationDbContext(DbContextOptions<ApplicationDbContext> options) : base(options)
    {
        
    }
    
    public DbSet<Racer> Racers { get; set; }
    public DbSet<Race> Races { get; set; }
    public DbSet<Track> Tracks { get; set; }
    public DbSet<TrackRace> TrackRaces { get; set; }
    public DbSet<RaceParticipation> RaceParticipations { get; set; }

    protected override void OnModelCreating(ModelBuilder modelBuilder)
    {
        base.OnModelCreating(modelBuilder);
        
        modelBuilder.Entity<TrackRace>().HasKey(tr => new { tr.TrackId, tr.RaceId });
        
        modelBuilder.Entity<RaceParticipation>().HasKey(rp=>new { rp.TrackId, rp.RaceId , rp.RacerId});

        modelBuilder.Entity<TrackRace>().HasOne(tr => tr.Track).WithMany(t => t.TrackRaces)
            .HasForeignKey(tr => tr.TrackId);
        
        modelBuilder.Entity<TrackRace>().HasOne(tr => tr.Race).WithMany(r => r.TrackRaces)
            .HasForeignKey(tr => tr.RaceId);
        modelBuilder.Entity<RaceParticipation>().HasOne(rp => rp.TrackRace).WithMany(tr => tr.Participations)
            .HasForeignKey(rp => new { rp.TrackId, rp.RaceId });
        modelBuilder.Entity<RaceParticipation>().HasOne(rp => rp.Racer).WithMany(r => r.Participations)
            .HasForeignKey(rp => rp.RacerId);

    }
    
    
    
}