using ConsoleApp1.Enums;
using ConsoleApp1.Structs;

namespace ConsoleApp1.Classes.Child_Ticket
{
    internal class VIPTicket : Ticket 
    {
        public bool LoungeAccess { get; set; }

        private decimal ServiceFee { get; } = 50m;

        public decimal PriceAfterServiceFee => Price + ServiceFee;

        public override TicketType Type => TicketType.VIP;

        public VIPTicket( bool loungeAccess, string movieName, decimal price) : base(movieName, price)
        {
            LoungeAccess = loungeAccess;
        }

        public override void Print()
        {
            base.Print();
            Console.WriteLine($"Lounge Access: {LoungeAccess}");
            Console.WriteLine($"Price After Service Fee: {PriceAfterServiceFee:C}");
        }
        
        public override object Clone()
        {
            return new VIPTicket(LoungeAccess,MovieName,Price)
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
            return $"[VIP Ticket] {base.ToString()}, Lounge Access: {LoungeAccess}, Price After Service Fee: {PriceAfterServiceFee:C}";
        }

        public override decimal CalculateFinalPrice()
        {
            return PriceAfterServiceFee;
        }
    }
}
