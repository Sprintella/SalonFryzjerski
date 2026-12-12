using SalonFryzjerski.Models;

namespace SalonFryzjerski.ViewModels;

public class AdminDashboardViewModel
{
    public int ActiveReservations { get; set; }
    public int PendingReservations { get; set; }
    public int ApprovedReservations { get; set; }
    public int TotalServices { get; set; }
    public int AvailableTimeSlots { get; set; }
    public List<Reservation> RecentReservations { get; set; } = new();
}