using CinemaAdmin.Data;
using CinemaAdmin.Models;
using CinemaAdmin.ViewModels;
using Microsoft.EntityFrameworkCore;

namespace CinemaAdmin.Services;

public interface IDashboardService { Task<DashboardModel> GetAsync(); }

public sealed class DashboardService(CinemaDbContext db) : IDashboardService
{
    public async Task<DashboardModel> GetAsync() => new(
        await db.Movies.CountAsync(), await db.Categories.CountAsync(), await db.Cinemas.CountAsync(),
        await db.Actors.CountAsync(), await db.Movies.CountAsync(m => m.Status == MovieStatus.NowShowing),
        await db.Movies.CountAsync(m => m.Status == MovieStatus.Upcoming),
        await db.Movies.CountAsync(m => m.Status == MovieStatus.Ended),
        await db.Movies.AsNoTracking().Include(m => m.Category).Include(m => m.Cinema)
            .OrderByDescending(m => m.Id).Take(5).ToListAsync());
}
