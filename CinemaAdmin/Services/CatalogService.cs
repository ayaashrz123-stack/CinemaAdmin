using CinemaAdmin.Data;
using CinemaAdmin.Models;
using CinemaAdmin.ViewModels;
using Microsoft.EntityFrameworkCore;

namespace CinemaAdmin.Services;

public interface ICatalogService
{
    Task<IReadOnlyList<INamedEntity>> ListAsync(string kind, string? search);
    Task<INamedEntity?> FindAsync(string kind, int id);
    Task SaveAsync(string kind, CatalogForm form);
    Task<bool> DeleteAsync(string kind, int id);
}

public sealed class CatalogService(
    IRepository<Category> categories, IRepository<Cinema> cinemas,
    IRepository<Actor> actors, IRepository<Movie> movies, IImageStorage images) : ICatalogService
{
    public Task<IReadOnlyList<INamedEntity>> ListAsync(string kind, string? search) => kind switch {
        "categories" => ListCore(categories, search), "cinemas" => ListCore(cinemas, search),
        "actors" => ListCore(actors, search), _ => throw new ArgumentException("Invalid catalog.")
    };

    private static async Task<IReadOnlyList<INamedEntity>> ListCore<T>(IRepository<T> repository, string? search)
        where T : class, INamedEntity
    {
        var query = repository.Query.AsNoTracking();
        if (!string.IsNullOrWhiteSpace(search)) {
            var term = search.Trim().ToLower();
            query = query.Where(x => x.Name.ToLower().Contains(term) || x.Description.ToLower().Contains(term));
        }
        return (await query.OrderBy(x => x.Name).ToListAsync()).Cast<INamedEntity>().ToList();
    }

    public async Task<INamedEntity?> FindAsync(string kind, int id) => kind switch {
        "categories" => await categories.FindAsync(id), "cinemas" => await cinemas.FindAsync(id),
        "actors" => await actors.FindAsync(id), _ => null
    };

    public Task SaveAsync(string kind, CatalogForm form) => kind switch {
        "categories" => SaveCore(categories, form), "cinemas" => SaveCore(cinemas, form),
        "actors" => SaveCore(actors, form), _ => throw new ArgumentException("Invalid catalog.")
    };

    private async Task SaveCore<T>(IRepository<T> repo, CatalogForm form) where T : class, INamedEntity, new()
    {
        var name = form.Name.Trim();
        if (name.Length < 2) throw new RuleException("Name", "Enter at least two characters.");
        var lower = name.ToLower();
        if (await repo.Query.AnyAsync(x => x.Id != form.Id && x.Name.ToLower() == lower))
            throw new RuleException("Name", "A record with this name already exists.");
        var entity = form.Id == 0 ? new T() : await repo.FindAsync(form.Id);
        if (entity is null) throw new RuleException("", "Record not found.");
        if (entity is Cinema && string.IsNullOrWhiteSpace(form.Address))
            throw new RuleException("Address", "Enter the cinema address.");
        string? newImage = null, oldImage = null;
        if (entity is IImageEntity picture) {
            oldImage = picture.ImagePath;
            await images.ValidateAsync(form.Image, "Image");
            newImage = await images.SaveAsync(form.Image);
            if (newImage is not null || form.RemoveImage) picture.ImagePath = newImage;
        }
        entity.Name = name;
        entity.Description = form.Description?.Trim() ?? "";
        if (entity is Cinema cinema) cinema.Address = form.Address!.Trim();
        if (form.Id == 0) repo.Add(entity);
        try { await repo.SaveAsync(); }
        catch { images.Delete(newImage); throw; }
        if (newImage is not null || form.RemoveImage) images.Delete(oldImage);
    }

    public async Task<bool> DeleteAsync(string kind, int id)
    {
        switch (kind) {
            case "categories":
                if (await movies.Query.AnyAsync(m => m.CategoryId == id))
                    throw new RuleException("", "This category is used by a movie. Reassign its movies first.");
                return await DeleteCore(categories, id);
            case "cinemas":
                if (await movies.Query.AnyAsync(m => m.CinemaId == id))
                    throw new RuleException("", "This cinema is used by a movie. Reassign its movies first.");
                return await DeleteCore(cinemas, id);
            case "actors":
                if (await movies.Query.AnyAsync(m => m.Actors.Any(a => a.Id == id)))
                    throw new RuleException("", "This actor is assigned to a movie. Remove the assignment first.");
                return await DeleteCore(actors, id);
            default: return false;
        }
    }

    private async Task<bool> DeleteCore<T>(IRepository<T> repo, int id) where T : class, INamedEntity
    {
        var entity = await repo.FindAsync(id);
        if (entity is null) return false;
        repo.Remove(entity);
        await repo.SaveAsync();
        if (entity is IImageEntity photo) images.Delete(photo.ImagePath);
        return true;
    }
}
