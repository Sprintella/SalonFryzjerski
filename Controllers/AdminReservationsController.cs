using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using SalonFryzjerski.Data;
using SalonFryzjerski.Models;

namespace SalonFryzjerski.Controllers;

[Authorize(Roles = "Admin")]
public class AdminReservationsController : Controller
{
    private readonly ApplicationDbContext _context;

    public AdminReservationsController(ApplicationDbContext context)
    {
        _context = context;
    }

    public async Task<IActionResult> Index(string? status = null)
    {
        var query = _context.Reservations
            .Include(r => r.User)
            .Include(r => r.Service)
            .AsQueryable();

        if (!string.IsNullOrWhiteSpace(status))
        {
            query = query.Where(r => r.Status == status);
        }

        var reservations = await query
            .OrderBy(r => r.Status == ReservationStatus.Pending ? 0 : 1)
            .ThenBy(r => r.Date)
            .ToListAsync();
        
        ViewBag.SelectedStatus = status ?? "";
        return View(reservations);
    }

    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> Approve(int id)
    {
        var reservation = await _context.Reservations.FindAsync(id);
        if (reservation is null)
        {
            return NotFound();
        }

        if (reservation.Status != ReservationStatus.Pending)
        {
            TempData["Error"] = "Zatwierdzić można tylko rezerwację ze statusem 'Oczekująca'.";
            return RedirectToAction(nameof(Index));
        }

        reservation.Status = ReservationStatus.Approved;
        await _context.SaveChangesAsync();

        TempData["Success"] = $"Zatwierdzono rezerwację na {reservation.Date:dd.MM.yyyy HH:mm}.";
        return RedirectToAction(nameof(Index));
    }

    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> Reject(int id)
    {
        var reservation = await _context.Reservations.FindAsync(id);
        if (reservation is null)
        {
            return NotFound();
        }

        if (reservation.Status != ReservationStatus.Pending && reservation.Status != ReservationStatus.Approved)
        {
            TempData["Error"] = "Ta rezerwacja została już wcześniej odrzucona lub anulowana.";
            return RedirectToAction(nameof(Index));
        }

        reservation.Status = ReservationStatus.Rejected;

        // Zwolnienie terminu, jeśli wizyta jeszcze się nie odbyła
        if (reservation.TimeSlotId.HasValue)
        {
            var slot = await _context.TimeSlots.FindAsync(reservation.TimeSlotId.Value);
            if (slot is not null && slot.StartTime > DateTime.Now)
            {
                slot.IsAvailable = true;
            }
        }

        await _context.SaveChangesAsync();

        TempData["Success"] = $"Odrzucono rezerwację na {reservation.Date:dd.MM.yyyy HH:mm}, a termin wrócił do grafiku.";
        return RedirectToAction(nameof(Index));
    }

    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> Delete(int id)
    {
        var reservation = await _context.Reservations.FindAsync(id);
        if (reservation is null)
        {
            return NotFound();
        }

        if (reservation.Status == ReservationStatus.Pending || reservation.Status == ReservationStatus.Approved)
        {
            TempData["Error"] = "Nie można usunąć aktywnej rezerwacji. Najpierw ją odrzuć.";
            return RedirectToAction(nameof(Index));
        }

        _context.Reservations.Remove(reservation);
        await _context.SaveChangesAsync();

        TempData["Success"] = "Usunięto rezerwację z historii.";
        return RedirectToAction(nameof(Index));
    }
}