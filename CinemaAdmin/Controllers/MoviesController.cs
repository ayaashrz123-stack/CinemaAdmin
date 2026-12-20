using CinemaAdmin.Models;
using CinemaAdmin.Services;
using CinemaAdmin.ViewModels;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;

namespace CinemaAdmin.Controllers;

public sealed class MoviesController(IMovieService service) : Controller
{
    public async Task<IActionResult> Index(string? search, MovieStatus? status) =>
        View(new MovieIndex(await service.ListAsync(search, status), search, status));

    public async Task<IActionResult> Details(int id)
    {
        var movie = await service.FindAsync(id);
        return movie is null ? NotFound() : View(movie);
    }
    public async Task<IActionResult> Create()
    {
        var form = new MovieForm { ShowDateTime = DateTime.Now, Status = MovieStatus.Upcoming };
        await service.PopulateOptionsAsync(form);
        return View("Form", form);
    }
    public async Task<IActionResult> Edit(int id)
    {
        var movie = await service.FindAsync(id);
        if (movie is null) return NotFound();
        var form = new MovieForm {
            Id = movie.Id, Name = movie.Name, Description = movie.Description, Price = movie.Price,
            Status = movie.Status, ShowDateTime = movie.ShowDateTime, CategoryId = movie.CategoryId,
            CinemaId = movie.CinemaId, ActorIds = movie.Actors.Select(a => a.Id).ToList(),
            ExistingMainImage = movie.MainImagePath, ExistingSubImages = movie.SubImages.ToList()
        };
        await service.PopulateOptionsAsync(form);
        return View("Form", form);
    }
    [HttpPost, ValidateAntiForgeryToken]
    [RequestSizeLimit(60 * 1024 * 1024)]
    public async Task<IActionResult> Save(MovieForm form)
    {
        if (form.Id != 0) {
            var previous = await service.FindAsync(form.Id);
            if (previous is null) return NotFound();
            form.ExistingMainImage = previous.MainImagePath;
            form.ExistingSubImages = previous.SubImages.ToList();
        }
        if (ModelState.IsValid) {
            try {
                await service.SaveAsync(form);
                TempData["Success"] = form.Id == 0 ? "Movie created successfully." : "Movie updated successfully.";
                return RedirectToAction(nameof(Index));
            } catch (RuleException e) { ModelState.AddModelError(e.Field, e.Message); }
            catch (DbUpdateException) { ModelState.AddModelError("", "The movie could not be saved. Please check its related records."); }
            catch (IOException) { ModelState.AddModelError("", "Could not store movie images. Please try again."); }
        }
        await service.PopulateOptionsAsync(form);
        return View("Form", form);
    }
    [HttpPost, ValidateAntiForgeryToken]
    public async Task<IActionResult> Delete(int id)
    {
        try {
            if (!await service.DeleteAsync(id)) return NotFound();
            TempData["Success"] = "Movie deleted successfully.";
        } catch (DbUpdateException) { TempData["Error"] = "Movie could not be deleted."; }
        return RedirectToAction(nameof(Index));
    }
}
