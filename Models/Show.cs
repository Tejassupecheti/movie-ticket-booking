namespace MOVIETICKETBOOKINGSYSTEM.Models;

public class Show : BaseEntity
{
    public string ShowName { get; set; } = "";

    public Movie Movie { get; set; }

    public Theater Theater { get; set; }

    public DateTime ShowTime { get; set; }

    public int AvailableSeats { get; set; }

    public Show(
        int id,
        string showName,
        Movie movie,
        Theater theater,
        DateTime showTime,
        int availableSeats)
    {
        Id = id;
        ShowName = showName;
        Movie = movie;
        Theater = theater;
        ShowTime = showTime;
        AvailableSeats = availableSeats;
    }
}