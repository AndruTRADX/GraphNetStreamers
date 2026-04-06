using GraphQLDirector.Models;
using Microsoft.EntityFrameworkCore;

namespace GraphQLDirector.Data;

public class ApiDbContext(DbContextOptions<ApiDbContext> options) : DbContext(options)
{
    public DbSet<Video> Videos { get; set; }
    public DbSet<Director> Directors { get; set; }
    public DbSet<Streamer> Streamers { get; set; }

    protected override void OnModelCreating(ModelBuilder modelBuilder)
    {
        modelBuilder.Entity<Streamer>()
            .HasMany(m => m.Videos)
            .WithOne(m => m.Streamer)
            .HasForeignKey(m => m.StreamerId)
            .IsRequired()
            .OnDelete(DeleteBehavior.Restrict);


        modelBuilder.Entity<Director>()
            .HasMany(v => v.Videos)
            .WithOne(m => m.Director)
            .HasForeignKey(d => d.DirectorId)
            .IsRequired()
            .OnDelete(DeleteBehavior.Restrict);
    }
}
