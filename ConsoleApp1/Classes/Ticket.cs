namespace ConsoleApp1.Classes
{
    internal class Ticket
    {
        private string movieName = string.Empty;

        private decimal price = 0;

        public string MovieName
        {
            get => movieName;
            set
            {
                if (!string.IsNullOrWhiteSpace(value))
                    movieName = value;
            }
        }

        public decimal Price
        {
            get => price;
            set
            {
                if (value > 0)
                    price = value;
            }
        }

        public int TicketId { get; }

        private static int ticketCounter = 0;

        public decimal PriceAfterTax => Price * 1.14m;


        public Ticket(string movieName, decimal price)
        {
            TicketId = ++ticketCounter;
            MovieName = movieName;
            Price = price;
        }

        public static int GetTotalTickets() => ticketCounter;


        public override string ToString()
        {
            return $"Ticket ID: {TicketId}, Movie: {MovieName}, Price: {Price:C}, Price After Tax: {PriceAfterTax:C}";
        }



    }
}
