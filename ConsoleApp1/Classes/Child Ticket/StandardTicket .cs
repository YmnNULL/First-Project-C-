using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ConsoleApp1.Classes.Child_Ticket
{
    internal class StandardTicket : Ticket
    {

        public string SeatNumber { get; set; }

        public StandardTicket(string seatNumber, string movieName, decimal price) : base(movieName, price)
        {
            SeatNumber = seatNumber;
        }

        public override void PrintTicket()
        {
            base.PrintTicket();
            Console.WriteLine($"Seat Number: {SeatNumber}");
        }

         public override string ToString()
        {
            return $"[Standard Ticket] {base.ToString()}, Seat Number: {SeatNumber}";
        }
    }
}
