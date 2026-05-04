using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ConsoleApp1.Classes
{
    internal static class BookingHelper
    {
        private static int bookingCounter = 0;

        public static double CalcGroupDiscount(int numberOfTickets, double pricePerTicket)
        {
            if (numberOfTickets <= 0 || pricePerTicket <= 0)
                return 0;

            double totalPrice = numberOfTickets * pricePerTicket;

            if (numberOfTickets >= 5)
                return totalPrice * 0.9;

            return totalPrice;
        }

        public static string GenerateBookingReference()
        {
            bookingCounter++;
            return $"BK-{bookingCounter}";
        }
    }
}
