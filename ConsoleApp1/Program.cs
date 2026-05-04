using ConsoleApp1.Classes;
using ConsoleApp1.Enums;
using ConsoleApp1.Structs;

namespace ConsoleApp1
{
    internal class Program
    {
        static void Main(string[] args)
        {

            #region Part 1

                TicketBooking ticket01 = GetTicketBooking();
                Console.Clear();
                TicketBooking ticket02 = GetTicketBooking();
                Console.Clear();
                TicketBooking ticket03 = GetTicketBooking();
                Console.Clear();

                Cinema cinema = new Cinema();

                cinema.AddTicket(ticket01);
                cinema.AddTicket(ticket02);
                cinema.AddTicket(ticket03);

                for (int i = 0; i < cinema.bookingLength; i++)
                {
                    if(cinema[i] == null)
                    {
                        continue;
                    }
                    Console.WriteLine($"Data Ticket {i + 1}:");
                    cinema[i]?.PrintTicket();
                    Console.WriteLine("====================================");
                }

            #endregion

            Console.WriteLine("Press any key to exit...");
            Console.ReadKey();
            Console.Clear();
            
            #region Part 2

                Console.WriteLine("Enter movie name to search: ");
                string searchMovie = Console.ReadLine();
                TicketBooking? foundTicket = cinema.GetMovieByName(searchMovie);
                if (foundTicket != null)
                {
                    Console.WriteLine("Ticket found:");
                    foundTicket.PrintTicket();
                }
                else
                {
                    Console.WriteLine("No ticket found for the specified movie.");
                }
            #endregion

            Console.WriteLine("Press any key to exit...");
            Console.ReadKey();
            Console.Clear();

            #region Part 3

            Console.WriteLine("Total Tickets Booked: " + TicketBooking.TotalTicketsBooked);
                Console.WriteLine("Total Tickets Sold: " + TicketBooking.GetTotalTicketsSold());


            #endregion

            Console.WriteLine("Press any key to exit...");
            Console.ReadKey();
            Console.Clear();

            #region Part 4

                Console.WriteLine($"Booking ref 01 : {BookingHelper.GenerateBookingReference()} ");
                Console.WriteLine($"Booking ref 02 : {BookingHelper.GenerateBookingReference()} ");

            #endregion

            Console.WriteLine("Press any key to exit...");
            Console.ReadKey();
            Console.Clear();

            #region Part 5

                int numberOfTickets = 5;
                double pricePerTicket = 80;
                double discount = BookingHelper.CalcGroupDiscount(numberOfTickets, pricePerTicket);
                Console.WriteLine($"Group Discount for {numberOfTickets} tickets at ${pricePerTicket} each: ${discount}"); 

            #endregion

        }

        public static TicketType GetTypeTicket(int value)
        {
            switch (value)
            {
                case 0:
                    return TicketType.Standard;
                case 1:
                    return TicketType.VIP;
                case 2:
                    return TicketType.IMAX;
                default:
                    return TicketType.Standard;
            }
        }

        #region Ask User
        public static TicketBooking GetTicketBooking()
        {
            string movieName;
            Console.WriteLine("Enter data for Ticket:");
            Console.Write("Movie Name: ");
            movieName = Console.ReadLine();

            Console.Write("Enter Ticket Type (0 = Standard , 1 = VIP , 2 = IMAX ): ");
            int type;
            while (!int.TryParse(Console.ReadLine(), out type) || type < 0 || type > 2)
            {
                Console.Write("Invalid input. Enter 0, 1, or 2: ");
            }

            TicketType ticketType = GetTypeTicket(type);

            Console.Write("Enter Seat Row (A - Z ): ");
            char row = char.ToUpper(Console.ReadKey().KeyChar);
            while (row < 'A' || row > 'Z')
            {
                Console.WriteLine();
                Console.Write("Enter Seat Row (A - Z ): ");
                row = char.ToUpper(Console.ReadKey().KeyChar);
            }
            Console.WriteLine();
            Console.Write("Enter Seat Number: ");
            int seatNumber;
            while (!int.TryParse(Console.ReadLine(), out seatNumber))
            {
                Console.Write("Invalid input. Enter Seat Number : ");
            }

            double price;

            Console.Write("Enter Price: ");
            while (!double.TryParse(Console.ReadLine(), out price))
            {
                Console.Write("Invalid input. Enter Price : ");
            }

            return new(movieName, ticketType, new SeatLocation(row, seatNumber), price);
        }

        #endregion

    }
}
