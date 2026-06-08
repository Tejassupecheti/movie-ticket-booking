using MOVIETICKETBOOKINGSYSTEM.Exceptions;
using MOVIETICKETBOOKINGSYSTEM.Interfaces;
using MOVIETICKETBOOKINGSYSTEM.Models;
using MOVIETICKETBOOKINGSYSTEM.Services;

namespace MOVIETICKETBOOKINGSYSTEM;

public class Program
{
    public static void Main()
    {
        Console.WriteLine(" MOVIE TICKET BOOKING SYSTEM ");
        try
        {
            Console.WriteLine("\nAvailable Movies");
            Console.WriteLine("1. OG");
            Console.WriteLine("2. Salaar");
            Console.WriteLine("3. Pushpa");

            Console.Write("Select Movie : ");
            int movieChoice = Convert.ToInt32(Console.ReadLine());

            Movie movie;

            if (movieChoice == 1)
            {
                movie = new Movie(1, "OG", "Telugu", 180);
            }
            else if (movieChoice == 2)
            {
                movie = new Movie(2, "Salaar", "Telugu", 175);
            }
            else
            {
                movie = new Movie(3, "Pushpa", "Telugu", 170);
            }

            Console.WriteLine("\nAvailable Theaters");
            Console.WriteLine("1. PSX");
            Console.WriteLine("2. PVR");
            Console.WriteLine("3. INOX");

            Console.Write("Select Theater : ");
            int theaterChoice =
                Convert.ToInt32(Console.ReadLine());

            Theater theater;

            if (theaterChoice == 1)
            {
                theater = new Theater(
                    1,
                    "PSX",
                    "Hyderabad");
            }
            else if (theaterChoice == 2)
            {
                theater = new Theater(
                    2,
                    "PVR",
                    "Hyderabad");
            }
            else
            {
                theater = new Theater(
                    3,
                    "INOX",
                    "Hyderabad");
            }

            Console.WriteLine("\nAvailable Shows");
            Console.WriteLine("1. Morning Show - 10:00 AM");
            Console.WriteLine("2. Matinee Show - 2:00 PM");
            Console.WriteLine("3. First Show - 6:00 PM");

            Console.Write("Select Show : ");
            int showChoice =
                Convert.ToInt32(Console.ReadLine());

            Show show;

            if (showChoice == 1)
            {
                show = new Show(
                    1,
                    "Morning Show",
                    movie,
                    theater,
                    DateTime.Today.AddHours(10),
                    30);
            }
            else if (showChoice == 2)
            {
                show = new Show(
                    2,
                    "Matinee Show",
                    movie,
                    theater,
                    DateTime.Today.AddHours(14),
                    30);
            }
            else
            {
                show = new Show(
                    3,
                    "First Show",
                    movie,
                    theater,
                    DateTime.Today.AddHours(18),
                    30);
            }


            Console.Write("Enter Customer Name : ");
            string customerName = Console.ReadLine()!;

            Console.Write("Enter Mobile Number : ");
            string mobileNumber = Console.ReadLine()!;
            Console.WriteLine("\nAvailable Seats");

            Console.WriteLine("A1 A2 A3 A4 A5");
            Console.WriteLine("B1 B2 B3 B4 B5");

            Console.Write("\nEnter Seat Numbers : ");

            string seatNumbers = Console.ReadLine()!;

            int ticketCount = seatNumbers.Split(',').Length;

            decimal amount = ticketCount * 200;

            Console.WriteLine($"Total Amount : ₹{amount}");
            Booking booking = new Booking(101, customerName, show, ticketCount, amount);

            booking.MobileNumber = mobileNumber;
            booking.SeatNumbers = seatNumbers;

            Console.WriteLine("\nPayment Mode");
            Console.WriteLine("1. UPI");
            Console.WriteLine("2. Card");

            Console.Write("Select Payment Mode : ");

            int paymentChoice =
                Convert.ToInt32(Console.ReadLine());

            IPaymentService paymentService;

            string paymentMode;

            if (paymentChoice == 1)
            {
                paymentService =
                    new UpiPaymentService();

                paymentMode = "UPI";
            }
            else
            {
                paymentService =
                    new CardPaymentService();

                paymentMode = "Card";
            }

            booking.PaymentMode = paymentMode;
            Console.WriteLine("\n========== MOVIE TICKET ==========");

            Console.WriteLine($"Customer : {customerName}");
            Console.WriteLine($"Mobile   : {mobileNumber}");

            Console.WriteLine($"Movie    : {movie.Title}");
            Console.WriteLine($"Theater  : {theater.Name}");

            Console.WriteLine($"Show     : {show.ShowName}");
            Console.WriteLine($"Time     : {show.ShowTime}");

            Console.WriteLine($"Seats    : {seatNumbers}");
            Console.WriteLine($"Tickets  : {ticketCount}");

            Console.WriteLine($"Amount   : ₹{amount}");
            Console.WriteLine($"Payment  : {paymentMode}");

            Console.WriteLine("==================================");


            INotificationService notificationService = new EmailNotificationService();

            FileService fileService = new FileService();

            BookingService bookingService = new BookingService(paymentService, notificationService, fileService);

            bookingService.BookTicket(booking);
            fileService.DisplayBookingHistory();

        }
        catch (BookingException ex)
        {
            Console.WriteLine($"Booking Error : {ex}");
        }
        catch (Exception ex)
        {
            Console.WriteLine($"System Error: {ex}");
        }
        finally
        {
            Console.WriteLine("\nApplication Closed");
        }

    }
}