using ConsoleApp1.Classes;

namespace ConsoleApp1.Extensions
{
    internal static class TicketExtension
    {
        public static string GenerateReceipt(this Ticket ticket)
        {
            return
                $"========== RECEIPT ==========\n" +
                $"Ticket ID: {ticket.TicketId}\n" +
                $"Movie: {ticket.MovieName}\n" +
                $"Type: {ticket.Type}\n" +
                $"Seat: {ticket.Seat.Row}{ticket.Seat.Number}\n" +
                $"Price: {ticket.Price:C}\n" +
                $"=============================";
        }

        public static decimal CalculateRevenue(this Ticket[] tickets)
        {
            decimal total = 0;

            foreach (var ticket in tickets)
            {
                total += ticket.Price;
            }

            return total;
        }
    }
}
