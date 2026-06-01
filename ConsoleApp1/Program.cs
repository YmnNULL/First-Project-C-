using ConsoleApp1.Classes;
using ConsoleApp1.Classes.Child_Ticket;
using ConsoleApp1.Enums;
using ConsoleApp1.interfaces;
using ConsoleApp1.Structs;

namespace ConsoleApp1
{
    internal class Program
    {
        static void Main(string[] args)
        {

            Console.WriteLine("Cinema Ticket Booking System");
            Console.WriteLine("============================");
            Thread.Sleep(5000);
            Console.Clear();

                Cinema cinema = new Cinema("My Cinema");
                cinema.OpenCinema();


                StandardTicket standardTicket = new StandardTicket("A5", "Inception", 80m);
                standardTicket.Type = TicketType.Standard;
                standardTicket.Seat = new SeatLocation('A', 5);

                VIPTicket vipTicket = new VIPTicket(true, "Avengers", 150m);
                vipTicket.Type = TicketType.VIP;
                vipTicket.Seat = new SeatLocation('B', 2);

                IMAXTicket imaxTicket = new IMAXTicket(true, "Dune", 130m);
                imaxTicket.Type = TicketType.IMAX;
                imaxTicket.Seat = new SeatLocation('C', 8);

                standardTicket.Book();
                vipTicket.Book();
                imaxTicket.Book();

                cinema.AddTicket(standardTicket);
                cinema.AddTicket(vipTicket);
                cinema.AddTicket(imaxTicket);

                Console.WriteLine("--- All Tickets ---");
                cinema.PrintAllTickets();
                Console.WriteLine();

            Console.Clear();


                Console.WriteLine("--- Clone Test ---");
                VIPTicket clonedVip = (VIPTicket)vipTicket.Clone();
                clonedVip.MovieName = "Interstellar";


                Console.Write("Original : ");
                vipTicket.Print();
                Console.Write("Clone    : ");
                clonedVip.Print();
                Console.WriteLine();


                Console.WriteLine("--- After Cancellation ---");
                standardTicket.Cancel();
                standardTicket.Print();
                Console.WriteLine();

                Console.WriteLine("--- BookingHelper.PrintAll ---");
                IPrintable[] printableTickets = { standardTicket, vipTicket, imaxTicket };
                BookingHelper.PrintAll(printableTickets);

            cinema.CloseCinema();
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
/*
        public static Ticket GetTicketBooking()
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

            decimal price;

            Console.Write("Enter Price: ");
            while (!decimal.TryParse(Console.ReadLine(), out price))
            {
                Console.Write("Invalid input. Enter Price : ");
            }

            return new(movieName, ticketType, new SeatLocation(row, seatNumber), price);
        }

*/

        #endregion

    }
}
