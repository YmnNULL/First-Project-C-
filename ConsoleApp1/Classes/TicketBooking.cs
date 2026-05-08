using ConsoleApp1.Enums;
using ConsoleApp1.Structs;

namespace ConsoleApp1.Classes
{
    internal class TicketBooking
    {

        private string movieName = string.Empty;

        private double price = 0;
        
        public string MovieName
        {
            get => movieName;
            set
            {
                if (!string.IsNullOrWhiteSpace(value))
                    movieName = value;
            }
        }

        public TicketType Type { get; set; }

        public SeatLocation Seat { get; set; }

        public double Price
        {
            get => price;
            set
            {
                if (value > 0)
                    price = value;  
            }
        }

        public double PriceAfterTax => Price * 1.14;

        private static int ticketCounter = 0;

        public static int TotalTicketsBooked => ticketCounter;

        public int TicketId { get; }

        public TicketBooking(string movieName) : this(movieName, TicketType.Standard, new ('A', 1), 50)
        {
        }

        public TicketBooking(string movieName, TicketType type, SeatLocation seat, double price)
        {
            TicketId = ++ticketCounter;
            MovieName = movieName;
            Type = type;
            Seat = seat;
            Price = price;

        }

        public void ApplyDiscount(ref double discountAmount)
        {
            if (discountAmount > 0 && discountAmount <= Price)
            {
                Price -= discountAmount;
                discountAmount = 0;
            }
        }

        public void PrintTicket()
        {
            Console.WriteLine($"Movie : {MovieName}");
            Console.WriteLine($"Type : {Type}");
            Console.WriteLine($"Seat: {Seat.Row}{Seat.Number}");
            Console.WriteLine($"Ticket ID : {TicketId}");
            Console.WriteLine($"Price: {Price}");
            Console.WriteLine($"Price After Tax: {PriceAfterTax}");
        }

        public static int GetTotalTicketsSold()
        {
            return ticketCounter;
        }
    }
}
