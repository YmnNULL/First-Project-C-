using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ConsoleApp1.Classes.Child_Ticket
{
    internal class IMAXTicket : Ticket
    {
        public bool Is3D { get; set; }

        public decimal FinalPrice => Is3D ? Price + 30 : Price;

        public IMAXTicket(bool is3D, string movieName, decimal price) : base(movieName, price)
        {
            Is3D = is3D;
        }

        public override void PrintTicket()
        {
            base.PrintTicket();

            Console.WriteLine($"3D: {(Is3D ? "Yes" : "No")}");
            Console.WriteLine($"Final Price: {FinalPrice}");
        }

        public override string ToString()
        {
            return $"[IMAX Ticket] {base.ToString()}, 3D: {Is3D}, Final Price: {FinalPrice:C}";

        }
    }
}