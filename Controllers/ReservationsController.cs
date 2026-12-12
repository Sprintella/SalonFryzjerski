using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Options;
using SalonFryzjerski.Data;
using SalonFryzjerski.Models;
using SalonFryzjerski.ViewModels;

namespace SalonFryzjerski.Controllers;

[Authorize(Roles = "User")]
public class ReservationsController : Controller
{
    private readonly ApplicationDbContext _context;
    private readonly UserManager<AppUser> _userManager;

    public ReservationsController(ApplicationDbContext context, UserManager<AppUser> userManager)
    {
        _context = context;
        _userManager = userManager;
    }

    public async Task<IActionResult> Index()
    {
        var userId = _userManager.GetUserId(User);
        if (userId is null)
        {
            return Challenge();
        }

        var reservations = await _context.Reservations
            .Include(r => r.Service)
            .Where(r => r.UserId == userId)
            .OrderByDescending(r => r.Date)
            .ToListAsync();

        return View(reservations);
    }

    [HttpGet]
    public async Task<IActionResult> Create(int? serviceId = null)
    {
        var model = new ReservationFormViewModel
        {
            ServiceId = serviceId
        };

        await PopulateListsAsync(model);
        return View(model);
    }

    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> Create(ReservationFormViewModel model)
    {
        var userId = _userManager.GetUserId(User);
        if (userId is null)
        {
            return Challenge();
        }

        if (!ModelState.IsValid)
        {
            await PopulateListsAsync(model);
            return View(model);
        }

        var service = await _context.Services.FindAsync(model.ServiceId!.Value);
        if (service is null)
        {
            ModelState.AddModelError(nameof(model.ServiceId), "Wybrana usługa nie istnieje.");
        }

        var slot = await _context.TimeSlots.FindAsync(model.TimeSlotId!.Value);
        if (slot is null || !slot.IsAvailable || slot.StartTime <= DateTime.Now)
        {
            ModelState.AddModelError(nameof(model.TimeSlotId), "Wybrany termin nie jest już dostępny. Wybierz inną godzinę.");
        }

        if (!ModelState.IsValid)
        {
            await PopulateListsAsync(model);
            return View(model);
        }

        var reservation = new Reservation
        {
            UserId = userId,
            ServiceId = service!.Id,
            TimeSlotId = slot!.Id,
            Date = slot.StartTime,
            Status = ReservationStatus.Pending,
            Notes = string.IsNullOrWhiteSpace(model.Notes) ? null : model.Notes.Trim()
        };

        // Zablokowanie terminu, aby inny klient nie mógł go zarezerwować w tym samym czasie
        slot.IsAvailable = false;

        _context.Reservations.Add(reservation);
        await _context.SaveChangesAsync();

        TempData["Success"] = $"Zarezerwowano wizytę '{service.Name}' na {slot.StartTime:dd.MM.yyyy HH:mm}. Oczekuje na zatwierdzenie.";
        return RedirectToAction(nameof(Index));
    }

    [HttpGet]
    public async Task<IActionResult> Edit(int id)
    {
        var userId = _userManager.GetUserId(User);
        var reservation = await _context.Reservations
            .FirstOrDefaultAsync(r => r.Id == id && r.UserId == userId);

        if (reservation is null)
        {
            return NotFound();
        }

        if (!CanBeModified(reservation))
        {
            TempData["Error"] = "Nie można edytować minionej, anulowanej ani odrzuconej rezerwacji.";
            return RedirectToAction(nameof(Index));
        }

        var model = new ReservationFormViewModel
        {
            Id = reservation.Id,
            ServiceId = reservation.ServiceId,
            TimeSlotId = reservation.TimeSlotId,
            Notes = reservation.Notes
        };

        await PopulateListsAsync(model, reservation.TimeSlotId);
        return View(model);
    }

    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> Edit(int id, ReservationFormViewModel model)
    {
        if (id != model.Id)
        {
            return NotFound();
        }

        var userId = _userManager.GetUserId(User);
        var reservation = await _context.Reservations
            .FirstOrDefaultAsync(r => r.Id == id && r.UserId == userId);

        if (reservation is null)
        {
            return NotFound();
        }

        if (!CanBeModified(reservation))
        {
            TempData["Error"] = "Nie można edytować minionej, anulowanej ani udrzuconej rezerwacji.";
            return RedirectToAction(nameof(Index));
        }

        if (!ModelState.IsValid)
        {
            await PopulateListsAsync(model, reservation.TimeSlotId);
            return View(model);
        }

        var service = await _context.Services.FindAsync(model.ServiceId!.Value);
        if (service is null)
        {
            ModelState.AddModelError(nameof(model.ServiceId), "Wybrana usługa nie istnieje.");
            await PopulateListsAsync(model, reservation.TimeSlotId);
            return View(model);
        }

        bool serviceChanged = reservation.ServiceId != service.Id;
        bool slotChanged = reservation.TimeSlotId != model.TimeSlotId!.Value;

        if (slotChanged)
        {
            var newSlot = await _context.TimeSlots.FindAsync(model.TimeSlotId.Value);
            if (newSlot is null || !newSlot.IsAvailable || newSlot.StartTime <= DateTime.Now)
            {
                ModelState.AddModelError(nameof(model.TimeSlotId), "Wybrany nowy termin nie jest już dostępny.");
                await PopulateListsAsync(model, reservation.TimeSlotId);
                return View(model);
            }

            // Zwolnienie poprzedniego terminu, jeśli nadal jest w przyszłości
            if (reservation.TimeSlotId.HasValue)
            {
                var oldSlot = await _context.TimeSlots.FindAsync(reservation.TimeSlotId.Value);
                if (oldSlot is not null && oldSlot.StartTime > DateTime.Now)
                {
                    oldSlot.IsAvailable = true;
                }
            }

            // Zajęcie nowego terminu
            newSlot.IsAvailable = false;
            reservation.TimeSlotId = newSlot.Id;
            reservation.Date = newSlot.StartTime;
        }

        reservation.ServiceId = service.Id;
        reservation.Notes = string.IsNullOrWhiteSpace(model.Notes) ? null : model.Notes.Trim();

        // Jeśli zmieniono usługę lub termin już zatwierdzonej wizyty, wraca ona do weryfikacji
        bool resetToPending = (serviceChanged || slotChanged) && reservation.Status == ReservationStatus.Approved;
        if (resetToPending)
        {
            reservation.Status = ReservationStatus.Pending;
        }

        await _context.SaveChangesAsync();

        TempData["Success"] = resetToPending
            ? "Zaktualizowano rezerwację. Ze względu na zmianę terminu lub usługi wymaga ponownego zatwierdzenia."
            : "Zaktualizowano dane rezerwacji.";

        return RedirectToAction(nameof(Index));
    }

    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> Cancel(int id)
    {
        var userId = _userManager.GetUserId(User);
        var reservation = await _context.Reservations
            .FirstOrDefaultAsync(r => r.Id == id && r.UserId == userId);

        if (reservation is null)
        {
            return NotFound();
        }

        if (reservation.Status != ReservationStatus.Pending && reservation.Status != ReservationStatus.Approved)
        {
            TempData["Error"] = "Ta rezerwacja została już wcześniej anulowana lub odrzucona.";
            return RedirectToAction(nameof(Index));
        }

        reservation.Status = ReservationStatus.Cancelled;

        if (reservation.TimeSlotId.HasValue)
        {
            var slot = await _context.TimeSlots.FindAsync(reservation.TimeSlotId.Value);
            if (slot is not null && slot.StartTime > DateTime.Now)
            {
                slot.IsAvailable = true;
            }
        }

        await _context.SaveChangesAsync();

        TempData["Success"] = "Rezerwacja została anulowana, a termin wrócił do grafiku.";
        return RedirectToAction(nameof(Index));
    }

    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> Delete(int id)
    {
        var userId = _userManager.GetUserId(User);
        var reservation = await _context.Reservations
            .FirstOrDefaultAsync(r => r.Id == id && r.UserId == userId);

        if (reservation is null)
        {
            return NotFound();
        }

        if (reservation.Status == ReservationStatus.Pending || reservation.Status == ReservationStatus.Approved)
        {
            TempData["Error"] = "Aktywną rezerwację należy najpierw anulować.";
            return RedirectToAction(nameof(Index));
        }

        _context.Reservations.Remove(reservation);
        await _context.SaveChangesAsync();

        TempData["Success"] = "Usunięto rezerwację z historii.";
        return RedirectToAction(nameof(Index));
    }

    private static bool CanBeModified(Reservation reservation) =>
        (reservation.Status == ReservationStatus.Pending || reservation.Status == ReservationStatus.Approved)
        && reservation.Date > DateTime.Now;

    private async Task PopulateListsAsync(ReservationFormViewModel model, int? currentTimeSlotId = null)
    {
        var now = DateTime.Now;

        model.AvailableServices = await _context.Services
            .OrderBy(s => s.Name)
            .ToListAsync();

        model.AvailableTimeSlots = await _context.TimeSlots
            .Where(t => (t.IsAvailable && t.StartTime > now) || (currentTimeSlotId.HasValue && t.Id == currentTimeSlotId.Value))
            .OrderBy(t => t.StartTime)
            .ToListAsync();
    }
}