namespace ConsoleApp1.Classes
{
    internal class Cinema
    {
        private Ticket?[] tickets = new Ticket?[20];
        
        public int TicketsLength => tickets.Length;

        public string CinemaName { get; set; }

        public Projector Projector { get; }

        public Cinema(string cinemaName)
        {
            CinemaName = cinemaName;
            Projector = new Projector();
        }


        public Ticket? this[int index]
        {
            get
            {
                if (index >= 0 && index < tickets.Length)
                    return tickets[index];
                
                return null;
            }
            set
            {
                if (index >= 0 && index < tickets.Length)
                    tickets[index] = value;
            }
        }

        public Ticket? GetMovieByName(string movieName)
        {
            if (string.IsNullOrWhiteSpace(movieName))
                return null;

            for (int i = 0; i < tickets.Length; i++)
            {
                if (tickets[i] != null && tickets[i]?.MovieName == movieName)
                {
                    return tickets[i];
                }
            }

            return null;
        }

        public bool AddTicket(Ticket ticketBooking)
        {
            if (ticketBooking == null)
                return false;

            for (int i = 0; i < tickets.Length; i++)
            {
                if (tickets[i] == null)
                {
                    tickets[i] = ticketBooking;
                    return true;
                }
            }
            return false;
        }


        public void PrintAllTickets()
        {
            for (int i = 0; i < tickets.Length; i++)
            {
                if (tickets[i] != null)
                {
                    tickets[i]!.PrintTicket();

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

        public static void ProcessTicket(Ticket t)
        {
            t.PrintTicket();
        }

    }
}
