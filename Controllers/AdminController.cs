using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using SalonFryzjerski.Data;
using SalonFryzjerski.Models;
using SalonFryzjerski.ViewModels;

namespace SalonFryzjerski.Controllers;

[Authorize(Roles = "Admin")]
public class AdminController : Controller
{
    private readonly ApplicationDbContext _context;

    public AdminController(ApplicationDbContext context)
    {
        _context = context;
    }

    public async Task<IActionResult> Index()
    {
        var now = DateTime.Now;

        var pending = await _context.Reservations
            .CountAsync(r => r.Status == ReservationStatus.Pending);
        
        var approved = await _context.Reservations
            .CountAsync(r => r.Status == ReservationStatus.Approved);

        var model = new AdminDashboardViewModel
        {
            PendingReservations = pending,
            ApprovedReservations = approved,
            ActiveReservations = pending + approved,
            TotalServices = await _context.Services.CountAsync(),
            AvailableTimeSlots = await _context.TimeSlots
                .CountAsync(t => t.IsAvailable && t.StartTime > now),
            RecentReservations = await _context.Reservations
                .Include(r => r.User)
                .Include(r => r.Service)
                .OrderByDescending(r => r.Id)
                .Take(5)
                .ToListAsync()
        };

        return View(model);
    }
}