using CinemaAdmin.Models;
using CinemaAdmin.Services;
using CinemaAdmin.ViewModels;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;

namespace CinemaAdmin.Controllers;

[Route("Catalog/{kind:regex(^(categories|cinemas|actors)$)}")]
public sealed class CatalogController(ICatalogService service) : Controller
{
    private static string Title(string kind) => kind switch { "categories" => "Categories", "cinemas" => "Cinemas", _ => "Actors" };
    private static string Singular(string kind) => kind switch { "categories" => "Category", "cinemas" => "Cinema", _ => "Actor" };
    private void Setup(string kind) { ViewBag.Kind = kind; ViewBag.Title = Title(kind); ViewBag.Singular = Singular(kind); }
    private static CatalogForm Form(INamedEntity entity) => new() {
        Id = entity.Id, Name = entity.Name, Description = entity.Description,
        ExistingImage = (entity as IImageEntity)?.ImagePath, Address = (entity as Cinema)?.Address
    };
    [HttpGet("")]
    public async Task<IActionResult> Index(string kind, string? search)
    {
        Setup(kind);
        return View(new CatalogIndex(kind, Title(kind), await service.ListAsync(kind, search), search));
    }
    [HttpGet("details/{id:int}")]
    public async Task<IActionResult> Details(string kind, int id)
    {
        Setup(kind);
        var entity = await service.FindAsync(kind, id);
        return entity is null ? NotFound() : View(entity);
    }
    [HttpGet("create")]
    public IActionResult Create(string kind) { Setup(kind); return View("Form", new CatalogForm()); }
    [HttpGet("edit/{id:int}")]
    public async Task<IActionResult> Edit(string kind, int id)
    {
        Setup(kind);
        var entity = await service.FindAsync(kind, id);
        return entity is null ? NotFound() : View("Form", Form(entity));
    }
    [HttpPost("save"), ValidateAntiForgeryToken]
    public async Task<IActionResult> Save(string kind, CatalogForm form)
    {
        Setup(kind);
        var entity = form.Id == 0 ? null : await service.FindAsync(kind, form.Id);
        if (form.Id != 0 && entity is null) return NotFound();
        form.ExistingImage = (entity as IImageEntity)?.ImagePath;
        if (ModelState.IsValid) {
            try {
                await service.SaveAsync(kind, form);
                TempData["Success"] = Singular(kind) + (form.Id == 0 ? " created successfully." : " updated successfully.");
                return RedirectToAction(nameof(Index), new { kind });
            } catch (RuleException e) { ModelState.AddModelError(e.Field, e.Message); }
            catch (DbUpdateException) { ModelState.AddModelError("", "Could not save the record. Check for duplicate names."); }
            catch (IOException) { ModelState.AddModelError("", "Could not store the image. Try again."); }
        }
        return View("Form", form);
    }
    [HttpPost("delete/{id:int}"), ValidateAntiForgeryToken]
    public async Task<IActionResult> Delete(string kind, int id)
    {
        try {
            if (!await service.DeleteAsync(kind, id)) return NotFound();
            TempData["Success"] = Singular(kind) + " deleted successfully.";
        } catch (RuleException e) { TempData["Error"] = e.Message; }
        catch (DbUpdateException) { TempData["Error"] = "Record is used by another item and could not be deleted."; }
        return RedirectToAction(nameof(Index), new { kind });
    }
}
