using System.ComponentModel.DataAnnotations;

namespace CinemaAdmin.Models;

public interface IEntity { int Id { get; set; } }

public interface INamedEntity : IEntity
{
    string Name { get; set; }
    string Description { get; set; }
}

public interface IImageEntity : INamedEntity
{
    string? ImagePath { get; set; }
}

public class Category : INamedEntity
{
    public int Id { get; set; }
    [MaxLength(100)] public string Name { get; set; } = "";
    [MaxLength(1000)] public string Description { get; set; } = "";
    public ICollection<Movie> Movies { get; set; } = new List<Movie>();
}

public class Cinema : IImageEntity
{
    public int Id { get; set; }
    [MaxLength(100)] public string Name { get; set; } = "";
    [MaxLength(1000)] public string Description { get; set; } = "";
    [MaxLength(200)] public string Address { get; set; } = "";
    public string? ImagePath { get; set; }
    public ICollection<Movie> Movies { get; set; } = new List<Movie>();
}

public class Actor : IImageEntity
{
    public int Id { get; set; }
    [MaxLength(100)] public string Name { get; set; } = "";
    [MaxLength(1000)] public string Description { get; set; } = "";
    public string? ImagePath { get; set; }
    public ICollection<Movie> Movies { get; set; } = new List<Movie>();
}

public enum MovieStatus { Upcoming, NowShowing, Ended }

public class Movie : INamedEntity
{
    public int Id { get; set; }
    [MaxLength(100)] public string Name { get; set; } = "";
    [MaxLength(1000)] public string Description { get; set; } = "";
    public decimal Price { get; set; }
    public MovieStatus Status { get; set; }
    public DateTime ShowDateTime { get; set; }
    public string? MainImagePath { get; set; }
    public int CategoryId { get; set; }
    public Category Category { get; set; } = null!;
    public int CinemaId { get; set; }
    public Cinema Cinema { get; set; } = null!;
    public ICollection<Actor> Actors { get; set; } = new List<Actor>();
    public ICollection<MovieImage> SubImages { get; set; } = new List<MovieImage>();
}
public class MovieImage : IEntity
{
    public int Id { get; set; }
    public int MovieId { get; set; }
    public Movie Movie { get; set; } = null!;
    public string ImagePath { get; set; } = "";
}
