namespace ConsoleApp1.Classes
{
    internal partial class Cinema
    {
        private Ticket?[] tickets = new Ticket?[20];
        
        public int TicketsLength => tickets.Length;

        public string CinemaName { get; set; }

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
    }
}
