using ConsoleApp1.Structs;
namespace ConsoleApp1.Classes.Child_Ticket
{
    internal class StandardTicket : Ticket 
    {

        public string SeatNumber { get; set; }

        public StandardTicket(string seatNumber, string movieName, decimal price) : base(movieName, price)
        {
            SeatNumber = seatNumber;
        }

        public override void Print()
        {
            base.Print();
            Console.WriteLine($"Seat Number: {SeatNumber}");
        }

        public override object Clone()
        {
            return new StandardTicket(SeatNumber,MovieName, Price)
            {
                Type = Type,
                Seat = new SeatLocation
                {
                    Row = Seat.Row,
                    Number = Seat.Number
                }
            };
        }

        public override string ToString()
        {
            return $"[Standard Ticket] {base.ToString()}, Seat Number: {SeatNumber}";
        }
    }
}
