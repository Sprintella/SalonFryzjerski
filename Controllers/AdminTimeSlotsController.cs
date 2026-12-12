using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using SalonFryzjerski.Data;
using SalonFryzjerski.Models;

namespace SalonFryzjerski.Controllers;

[Authorize(Roles = "Admin")]
public class AdminTimeSlotsController : Controller
{
    private readonly ApplicationDbContext _context;

    public AdminTimeSlotsController(ApplicationDbContext context)
    {
        _context = context;
    }

    public async Task<IActionResult> Index()
    {
        var slots = await _context.TimeSlots
            .OrderBy(t => t.StartTime)
            .ToListAsync();

        return View(slots);
    }

    [HttpGet]
    public IActionResult Create()
    {
        var defaultSlot = new TimeSlot
        {
            StartTime = DateTime.Today.AddDays(1).AddHours(10),
            IsAvailable = true
        };

        return View(defaultSlot);
    }

    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> Create([Bind("StartTime,IsAvailable")] TimeSlot slot)
    {
        if (slot.StartTime <= DateTime.Now)
        {
            ModelState.AddModelError(nameof(slot.StartTime), "Termin musi być późniejszy niż obecna godzina.");
        }

        bool exists = await _context.TimeSlots.AnyAsync(t => t.StartTime == slot.StartTime);
        if (exists)
        {
            ModelState.AddModelError(nameof(slot.StartTime), "Taki termin już istnieje w grafiku.");
        }

        if (!ModelState.IsValid)
        {
            return View(slot);
        }

        _context.TimeSlots.Add(slot);
        await _context.SaveChangesAsync();

        TempData["Success"] = $"Dodano termin {slot.StartTime:dd.MM.yyyy HH:mm}.";
        return RedirectToAction(nameof(Index));
    }

    [HttpGet]
    public async Task<IActionResult> Edit(int id)
    {
        var slot = await _context.TimeSlots.FindAsync(id);
        if (slot is null)
        {
            return NotFound();
        }

        return View(slot);
    }

    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> Edit(int id, [Bind("Id,StartTime,IsAvailable")] TimeSlot slot)
    {
        if (id != slot.Id)
        {
            return NotFound();
        }

        bool duplicate = await _context.TimeSlots
            .AnyAsync(t => t.StartTime == slot.StartTime && t.Id != id);

        if (duplicate)
        {
            ModelState.AddModelError(nameof(slot.StartTime), "Taki termin już istnieje w grafiku.");
        }

        if (!ModelState.IsValid)
        {
            return View(slot);
        }

        var existing = await _context.TimeSlots.FindAsync(id);
        if (existing is null)
        {
            return NotFound();
        }

        existing.StartTime = slot.StartTime;
        existing.IsAvailable = slot.IsAvailable;

        await _context.SaveChangesAsync();

        TempData["Success"] = $"Zaktualizowano termin {existing.StartTime:dd.MM.yyyy HH:mm}.";
        return RedirectToAction(nameof(Index));
    }

    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> Delete(int id)
    {
        var slot = await _context.TimeSlots.FindAsync(id);
        if (slot is null)
        {
            return NotFound();
        }

        bool hasActiveReservation = await _context.Reservations.AnyAsync(r =>
            r.TimeSlotId == id &&
            (r.Status == ReservationStatus.Pending || r.Status == ReservationStatus.Approved));

        if (hasActiveReservation)
        {
            TempData["Error"] = "Nie można usunąć terminu z aktywną rezerwacją. Najpierw odrzuć lub anuluj wizytę.";
            return RedirectToAction(nameof(Index));
        }

        _context.TimeSlots.Remove(slot);
        await _context.SaveChangesAsync();

        TempData["Success"] = $"Usunięto termin {slot.StartTime:dd.MM.yyyy HH:mm}.";
        return RedirectToAction(nameof(Index));
    }
}