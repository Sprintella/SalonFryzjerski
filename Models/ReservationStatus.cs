namespace SalonFryzjerski.Models;

public static class ReservationStatus
{
    public const string Pending = "Pending";
    public const string Approved = "Approved";
    public const string Rejected = "Rejected";
    public const string Cancelled = "Cancelled";

    public static string ToPolish(string status) => status switch
    {
        Pending => "Oczekująca",
        Approved => "Zatwierdzona",
        Rejected => "Odrzucona",
        Cancelled => "Anulowana",
        _ => status
    };
}