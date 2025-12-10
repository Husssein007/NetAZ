using ArenaZone.Api.Domain;
using Microsoft.EntityFrameworkCore;

namespace ArenaZone.Api.Infrastructure;

public class ArenaZoneDbContext : DbContext
{
    public ArenaZoneDbContext(DbContextOptions<ArenaZoneDbContext> options) : base(options) { }

    public DbSet<User> Users { get; set; }
    public DbSet<League> Leagues { get; set; }
    public DbSet<Team> Teams { get; set; }
    public DbSet<Player> Players { get; set; }
    public DbSet<Match> Matches { get; set; }
    public DbSet<Highlight> Highlights { get; set; }
    public DbSet<News> News { get; set; }
    public DbSet<UserFavoriteTeam> UserFavoriteTeams { get; set; }
    public DbSet<UserFavoritePlayer> UserFavoritePlayers { get; set; }

    protected override void OnModelCreating(ModelBuilder modelBuilder)
    {
        base.OnModelCreating(modelBuilder);

        modelBuilder.Entity<UserFavoriteTeam>()
            .HasKey(uft => new { uft.UserId, uft.TeamId });

        modelBuilder.Entity<UserFavoritePlayer>()
            .HasKey(ufp => new { ufp.UserId, ufp.PlayerId });

        modelBuilder.Entity<Match>()
            .HasOne(m => m.HomeTeam)
            .WithMany()
            .HasForeignKey(m => m.HomeTeamId)
            .OnDelete(DeleteBehavior.Restrict);

        modelBuilder.Entity<Match>()
            .HasOne(m => m.AwayTeam)
            .WithMany()
            .HasForeignKey(m => m.AwayTeamId)
            .OnDelete(DeleteBehavior.Restrict);
    }
}
