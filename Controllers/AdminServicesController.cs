using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using SalonFryzjerski.Data;
using SalonFryzjerski.Models;

namespace SalonFryzjerski.Controllers;

[Authorize(Roles = "Admin")]
public class AdminServicesController : Controller
{
    private readonly ApplicationDbContext _context;

    public AdminServicesController(ApplicationDbContext context)
    {
        _context = context;
    }

    public async Task<IActionResult> Index()
    {
        var services = await _context.Services
            .OrderBy(s => s.Name)
            .ToListAsync();

        return View(services);
    }

    [HttpGet]
    public IActionResult Create()
    {
        return View(new Service());
    }

    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> Create([Bind("Name,Description,Price,DurationMinutes")] Service service)
    {
        if (!ModelState.IsValid)
        {
            return View(service);
        }

        _context.Services.Add(service);
        await _context.SaveChangesAsync();

        TempData["Success"] = $"Dodano usługę '{service.Name}'.";
        return RedirectToAction(nameof(Index));
    }

    [HttpGet]
    public async Task<IActionResult> Edit(int id)
    {
        var service = await _context.Services.FindAsync(id);
        if (service is null)
        {
            return NotFound();
        }

        return View(service);
    }

    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> Edit(int id, [Bind("Id,Name,Description,Price,DurationMinutes")] Service service)
    {
        if (id != service.Id)
        {
            return NotFound();
        }

        if (!ModelState.IsValid)
        {
            return View(service);
        }

        var existing = await _context.Services.FindAsync(id);
        if (existing is null)
        {
            return NotFound();
        }

        existing.Name = service.Name;
        existing.Description = service.Description;
        existing.Price = service.Price;
        existing.DurationMinutes = service.DurationMinutes;

        await _context.SaveChangesAsync();

        TempData["Success"] = $"Zaktualizowano usługę '{existing.Name}'.";
        return RedirectToAction(nameof(Index));
    }

    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> Delete(int id)
    {
        var service = await _context.Services.FindAsync(id);
        if (service is null)
        {
            return NotFound();
        }

        bool hasReservations = await _context.Reservations.AnyAsync(r => r.ServiceId == id);
        if (hasReservations)
        {
            TempData["Error"] = "Nie można usunąć usługi, ponieważ istnieją powiązane z nią rezerwacje.";
            return RedirectToAction(nameof(Index));
        }

        _context.Services.Remove(service);
        await _context.SaveChangesAsync();

        TempData["Success"] = $"Usunięto usługę '{service.Name}'.";
        return RedirectToAction(nameof(Index));
    }
}