using CinemaAdmin.Data;
using CinemaAdmin.Models;
using CinemaAdmin.ViewModels;
using Microsoft.AspNetCore.Mvc.Rendering;
using Microsoft.EntityFrameworkCore;

namespace CinemaAdmin.Services;

public interface IMovieService
{
    Task<IReadOnlyList<Movie>> ListAsync(string? search, MovieStatus? status);
    Task<Movie?> FindAsync(int id);
    Task PopulateOptionsAsync(MovieForm form);
    Task SaveAsync(MovieForm form);
    Task<bool> DeleteAsync(int id);
}

public sealed class MovieService(IRepository<Movie> movies, IRepository<Category> categories,
    IRepository<Cinema> cinemas, IRepository<Actor> actors, IImageStorage images) : IMovieService
{
    private IQueryable<Movie> CompleteQuery => movies.Query.Include(m => m.Category).Include(m => m.Cinema)
        .Include(m => m.Actors).Include(m => m.SubImages).AsSplitQuery();

    public async Task<IReadOnlyList<Movie>> ListAsync(string? search, MovieStatus? status)
    {
        var query = CompleteQuery.AsNoTracking();
        if (!string.IsNullOrWhiteSpace(search)) {
            var term = search.ToLower().Trim();
            query = query.Where(m => m.Name.ToLower().Contains(term) || m.Category.Name.ToLower().Contains(term) || m.Cinema.Name.ToLower().Contains(term));
        }
        if (status.HasValue) query = query.Where(m => m.Status == status.Value);
        return await query.OrderByDescending(m => m.Id).ToListAsync();
    }

    public Task<Movie?> FindAsync(int id) => CompleteQuery.SingleOrDefaultAsync(m => m.Id == id);

    public async Task PopulateOptionsAsync(MovieForm form)
    {
        form.CategoryOptions = (await categories.Query.OrderBy(x => x.Name).ToListAsync())
            .Select(x => new SelectListItem(x.Name, x.Id.ToString()));
        form.CinemaOptions = (await cinemas.Query.OrderBy(x => x.Name).ToListAsync())
            .Select(x => new SelectListItem(x.Name, x.Id.ToString()));
        form.ActorOptions = (await actors.Query.OrderBy(x => x.Name).ToListAsync())
            .Select(x => new SelectListItem(x.Name, x.Id.ToString(), form.ActorIds.Contains(x.Id)));
    }

    public async Task SaveAsync(MovieForm form)
    {
        if (form.Name.Trim().Length < 2) throw new RuleException("Name", "Enter at least two characters.");
        if (form.Description.Trim().Length < 5) throw new RuleException("Description", "Enter at least five characters.");
        if (!form.CategoryId.HasValue || !await categories.Query.AnyAsync(x => x.Id == form.CategoryId.Value))
            throw new RuleException("CategoryId", "Select an existing category.");
        if (!form.CinemaId.HasValue || !await cinemas.Query.AnyAsync(x => x.Id == form.CinemaId.Value))
            throw new RuleException("CinemaId", "Select an existing cinema.");
        var selectedIds = form.ActorIds.Distinct().ToList();
        var cast = await actors.Query.Where(x => selectedIds.Contains(x.Id)).ToListAsync();
        if (cast.Count != selectedIds.Count) throw new RuleException("ActorIds", "Select valid actors.");
        var movie = form.Id == 0 ? new Movie() : await FindAsync(form.Id);
        if (movie is null) throw new RuleException("", "Movie not found.");

        var galleryToRemove = movie.SubImages.Where(x => form.RemoveSubImageIds.Contains(x.Id)).ToList();
        if (movie.SubImages.Count - galleryToRemove.Count + form.SubImages.Count > 10)
            throw new RuleException("SubImages", "A movie can have at most 10 gallery images.");
        await images.ValidateAsync(form.MainImage, "MainImage");
        foreach (var file in form.SubImages) await images.ValidateAsync(file, "SubImages");

        var oldMain = movie.MainImagePath;
        var savedFiles = new List<string>();
        try {
            var main = await images.SaveAsync(form.MainImage);
            if (main is not null) savedFiles.Add(main);
            if (main is not null || form.RemoveMainImage) movie.MainImagePath = main;

            foreach (var item in galleryToRemove) movie.SubImages.Remove(item);
            foreach (var file in form.SubImages) {
                var path = (await images.SaveAsync(file))!;
                savedFiles.Add(path);
                movie.SubImages.Add(new MovieImage { ImagePath = path });
            }
            movie.Name = form.Name.Trim();
            movie.Description = form.Description.Trim();
            movie.Price = form.Price!.Value;
            movie.Status = form.Status!.Value;
            movie.ShowDateTime = form.ShowDateTime!.Value;
            movie.CategoryId = form.CategoryId!.Value;
            movie.CinemaId = form.CinemaId!.Value;
            movie.Actors.Clear();
            foreach (var actor in cast) movie.Actors.Add(actor);
            if (form.Id == 0) movies.Add(movie);
            await movies.SaveAsync();
        } catch {
            foreach (var path in savedFiles) images.Delete(path);
            throw;
        }
        if (form.MainImage is not null || form.RemoveMainImage) images.Delete(oldMain);
        foreach (var item in galleryToRemove) images.Delete(item.ImagePath);
    }

    public async Task<bool> DeleteAsync(int id)
    {
        var movie = await FindAsync(id);
        if (movie is null) return false;
        var paths = movie.SubImages.Select(i => i.ImagePath).ToList();
        movies.Remove(movie);
        await movies.SaveAsync();
        images.Delete(movie.MainImagePath);
        foreach (var path in paths) images.Delete(path);
        return true;
    }
}
