using ConsoleApp1.Enums;
using ConsoleApp1.Structs;

namespace ConsoleApp1.Classes
{
    internal class Ticket
    {
        private string movieName = string.Empty;

        private decimal price = 0;

        private static int ticketCounter = 0;

        public int TicketId { get; }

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

        public decimal Price
        {
            get => price;
            set
            {
                if (value > 0)
                    price = value;
            }
        }

        public decimal PriceAfterTax => Price * 1.14m;

        public static int TotalTicketsBooked => ticketCounter;

        public Ticket(string movieName, decimal price)
        { 
            TicketId = ++ticketCounter;
            MovieName = movieName;
            Price = price; 
        }

        public Ticket(string movieName, TicketType type, SeatLocation seat, decimal price)
        {
            TicketId = ++ticketCounter;

            MovieName = movieName;
            Type = type;
            Seat = seat;
            Price = price;
        }

        public void SetPrice(decimal newPrice)
        {
            if (newPrice > 0)
                Price = newPrice;
        }

        public void SetPrice(decimal basePrice, decimal multiplier)
        {
            decimal finalPrice = basePrice * multiplier;

            if (finalPrice > 0)
                Price = finalPrice;
        }

        public void ApplyDiscount(ref decimal discountAmount)
        {
            if (discountAmount > 0 && discountAmount <= Price)
            {
                Price -= discountAmount;
                discountAmount = 0;
            }
        }

        public virtual void PrintTicket()
        {
            Console.WriteLine($"Ticket ID: {TicketId}");
            Console.WriteLine($"Movie Name: {MovieName}");
            Console.WriteLine($"Type: {Type}");
            Console.WriteLine($"Seat: {Seat.Row}{Seat.Number}");
            Console.WriteLine($"Price: {Price:C}");
            Console.WriteLine($"Price After Tax: {PriceAfterTax:C}");
        }

        public static int GetTotalTickets() => ticketCounter;

        public override string ToString()
        {
            return $"Ticket ID: {TicketId}, " +
                   $"Movie: {MovieName}, " +
                   $"Type: {Type}, " +
                   $"Seat: {Seat.Row}{Seat.Number}, " +
                   $"Price: {Price:C}, " +
                   $"Price After Tax: {PriceAfterTax:C}";
        }
    }
}
