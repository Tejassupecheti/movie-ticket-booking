namespace MOVIETICKETBOOKINGSYSTEM.Models;

public class Seat
{
    public string SeatNumber { get; set; } = "";
    public string Category { get; set; } = "";
    public bool IsBooked { get; set; }
}