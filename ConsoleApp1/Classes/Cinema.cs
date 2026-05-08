namespace ConsoleApp1.Classes
{
    internal class Cinema
    {
        private TicketBooking?[] bookings = new TicketBooking?[20];
        
        public int bookingLength => bookings.Length;

        public string CinemaName { get; set; }

        public Projector Projector { get; }

        public Cinema(string cinemaName)
        {
            CinemaName = cinemaName;
            Projector = new Projector();
        }


        public TicketBooking? this[int index]
        {
            get
            {
                if (index >= 0 && index < bookings.Length)
                    return bookings[index];
                
                return null;
            }
            set
            {
                if (index >= 0 && index < bookings.Length)
                    bookings[index] = value;
            }
        }

        public TicketBooking? GetMovieByName(string movieName)
        {
            if (string.IsNullOrWhiteSpace(movieName))
                return null;

            for (int i = 0; i < bookings.Length; i++)
            {
                if (bookings[i] != null && bookings[i]?.MovieName == movieName)
                {
                    return bookings[i];
                }
            }

            return null;
        }

        public bool AddTicket(TicketBooking ticketBooking)
        {
            if (ticketBooking == null)
                return false;

            for (int i = 0; i < bookings.Length; i++)
            {
                if (bookings[i] == null)
                {
                    bookings[i] = ticketBooking;
                    return true;
                }
            }
            return false;
        }


        public void PrintAllTickets()
        {
            for (int i = 0; i < bookings.Length; i++)
            {
                if (bookings[i] != null)
                {
                    bookings[i]!.PrintTicket();

                    Console.WriteLine("----------------");
                }
            }
        }

        public void OpenCinema()
        {
            Console.WriteLine($"{CinemaName} is now OPEN.");

            Projector.Start();
        }

        public void CloseCinema()
        {
            Console.WriteLine($"{CinemaName} is now CLOSED.");

            Projector.Stop();
        }

    }
}
