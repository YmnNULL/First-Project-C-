using ConsoleApp1.interfaces;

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

        public static void PrintAll(IPrintable[] items)
        {
            foreach (var item in items)
            {
                item.Print();
                Console.WriteLine("----------------");
            }
        }
    }
}
