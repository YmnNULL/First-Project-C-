using ConsoleApp1.Enums;
using ConsoleApp1.Structs;
namespace ConsoleApp1.Classes.Child_Ticket
{
    internal class IMAXTicket : Ticket 
    {
        public bool Is3D { get; set; }

        public decimal FinalPrice => Is3D ? Price + 30 : Price;

        public override TicketType Type => TicketType.IMAX; 

        public IMAXTicket(bool is3D, string movieName, decimal price) : base(movieName, price)
        {
            Is3D = is3D;
        }

        public override void Print()
        {
            base.Print();

            Console.WriteLine($"3D: {(Is3D ? "Yes" : "No")}");
            Console.WriteLine($"Final Price: {FinalPrice:C}");
        }

        public override object Clone()
        {
            return new IMAXTicket(Is3D,MovieName,Price)
            {
                Seat = new SeatLocation
                {
                    Row = Seat.Row,
                    Number = Seat.Number
                }
            };
        }

        public override string ToString()
        {
            return $"[IMAX Ticket] {base.ToString()}, 3D: {Is3D}, Final Price: {FinalPrice:C}";

        }

        public override decimal CalculateFinalPrice()
        {
            return FinalPrice;
        }
    }
}