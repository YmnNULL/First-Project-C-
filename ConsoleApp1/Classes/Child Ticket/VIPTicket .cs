using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ConsoleApp1.Classes.Child_Ticket
{
    internal class VIPTicket : Ticket
    {
        public bool LoungeAccess { get; set; }

        private decimal ServiceFee { get; } = 50m;

        public decimal PriceAfterServiceFee => Price + ServiceFee;

        public VIPTicket( bool loungeAccess, string movieName, decimal price) : base(movieName, price)
        {
            LoungeAccess = loungeAccess;
        }

        public override void PrintTicket()
        {
            base.PrintTicket();
            Console.WriteLine($"Lounge Access: {LoungeAccess}");
            Console.WriteLine($"Price After Service Fee: {PriceAfterServiceFee:C}");
        }

        public override string ToString()
        {
            return $"[VIP Ticket] {base.ToString()}, Lounge Access: {LoungeAccess}, Price After Service Fee: {PriceAfterServiceFee:C}";
        }

    }
}
