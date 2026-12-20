using CinemaAdmin.Models;
using Microsoft.AspNetCore.Mvc.Rendering;
using System.ComponentModel.DataAnnotations;

namespace CinemaAdmin.ViewModels;

public class CatalogForm
{
    public int Id { get; set; }
    [Required, StringLength(100, MinimumLength = 2)]
    public string Name { get; set; } = "";
    [StringLength(1000)]
    public string? Description { get; set; }
    [StringLength(200)]
    public string? Address { get; set; }
    public IFormFile? Image { get; set; }
    public string? ExistingImage { get; set; }
    public bool RemoveImage { get; set; }
}

public class MovieForm
{
    public int Id { get; set; }
    [Required, StringLength(100, MinimumLength = 2)] public string Name { get; set; } = "";
    [Required, StringLength(1000, MinimumLength = 5)] public string Description { get; set; } = "";
    [Required, Range(typeof(decimal), "0.01", "100000")] public decimal? Price { get; set; }
    [Required, EnumDataType(typeof(MovieStatus))] public MovieStatus? Status { get; set; }
    [Required, Display(Name = "Show date and time")] public DateTime? ShowDateTime { get; set; }
    [Required, Range(1, int.MaxValue, ErrorMessage = "Select a category.")] public int? CategoryId { get; set; }
    [Required, Range(1, int.MaxValue, ErrorMessage = "Select a cinema.")] public int? CinemaId { get; set; }
    public List<int> ActorIds { get; set; } = new();
    [Display(Name = "Main image")] public IFormFile? MainImage { get; set; }
    [Display(Name = "Gallery images")] public List<IFormFile> SubImages { get; set; } = new();
    public string? ExistingMainImage { get; set; }
    public bool RemoveMainImage { get; set; }
    public List<int> RemoveSubImageIds { get; set; } = new();
    public List<MovieImage> ExistingSubImages { get; set; } = new();
    public IEnumerable<SelectListItem> CategoryOptions { get; set; } = Array.Empty<SelectListItem>();
    public IEnumerable<SelectListItem> CinemaOptions { get; set; } = Array.Empty<SelectListItem>();
    public IEnumerable<SelectListItem> ActorOptions { get; set; } = Array.Empty<SelectListItem>();
}
public record CatalogIndex(string Kind, string Title, IReadOnlyList<INamedEntity> Items, string? Search);
public record MovieIndex(IReadOnlyList<Movie> Items, string? Search, MovieStatus? Status);
public record DashboardModel(int Movies, int Categories, int Cinemas, int Actors, int Showing, int Upcoming, int Ended, IReadOnlyList<Movie> Recent);
