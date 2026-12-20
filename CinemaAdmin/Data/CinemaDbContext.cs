using CinemaAdmin.Models;
using Microsoft.EntityFrameworkCore;

namespace CinemaAdmin.Data;

public class CinemaDbContext(DbContextOptions<CinemaDbContext> options) : DbContext(options)
{
    public DbSet<Category> Categories => Set<Category>();
    public DbSet<Cinema> Cinemas => Set<Cinema>();
    public DbSet<Actor> Actors => Set<Actor>();
    public DbSet<Movie> Movies => Set<Movie>();
    public DbSet<MovieImage> MovieImages => Set<MovieImage>();

    protected override void OnModelCreating(ModelBuilder modelBuilder)
    {
        modelBuilder.Entity<Category>().HasIndex(x => x.Name).IsUnique();
        modelBuilder.Entity<Cinema>().HasIndex(x => x.Name).IsUnique();
        modelBuilder.Entity<Actor>().HasIndex(x => x.Name).IsUnique();
        modelBuilder.Entity<Movie>().HasOne(x => x.Category).WithMany(x => x.Movies)
            .HasForeignKey(x => x.CategoryId).OnDelete(DeleteBehavior.Restrict);
        modelBuilder.Entity<Movie>().HasOne(x => x.Cinema).WithMany(x => x.Movies)
            .HasForeignKey(x => x.CinemaId).OnDelete(DeleteBehavior.Restrict);
        modelBuilder.Entity<Movie>().HasMany(x => x.Actors).WithMany(x => x.Movies)
            .UsingEntity("MovieActors");
        modelBuilder.Entity<Movie>().HasMany(x => x.SubImages).WithOne(x => x.Movie)
            .HasForeignKey(x => x.MovieId).OnDelete(DeleteBehavior.Cascade);
    }
}
