using ConsoleApp1.Classes;
using ConsoleApp1.Classes.Child_Ticket;
using ConsoleApp1.Enums;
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


                StandardTicket standardTicket = new StandardTicket("B5", "Standard Movie", 10.00m);
                VIPTicket vipTicket = new VIPTicket( true, "VIP Movie", 20.00m);
                IMAXTicket imaxTicket = new IMAXTicket( false, "IMAX Movie", 30.00m);


                Ticket ticket01 = GetTicketBooking();
                
                ticket01.SetPrice(15.00m);
                ticket01.SetPrice(10.00m, 1.5m);

                Console.Clear();
    

                cinema.AddTicket(ticket01);
                cinema.AddTicket(standardTicket);
                cinema.AddTicket(vipTicket);
                cinema.AddTicket(imaxTicket);
                
                Console.WriteLine("Current Bookings:");
                
                cinema.PrintAllTickets();    
                
                Cinema.ProcessTicket(standardTicket);

            Console.WriteLine("Press any key to exit...");
            Console.ReadKey();
            Console.Clear();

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

        #endregion

    }
}
