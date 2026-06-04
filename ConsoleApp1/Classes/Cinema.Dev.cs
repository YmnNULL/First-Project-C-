namespace ConsoleApp1.Classes
{
    internal partial class Cinema
    {
        public Projector Projector { get; }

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

        public void PrintAllTickets()
        {
            for (int i = 0; i < tickets.Length; i++)
            {
                if (tickets[i] != null)
                {
                    tickets[i]!.Print();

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
            t.Print();
        }


    }
}
