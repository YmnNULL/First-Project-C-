namespace ConsoleApp1.Structs
{
    internal struct SeatLocation
    {
        public char Row { get; set; }

        public int Number { get; set; }

        public SeatLocation(char row, int number)
        {
            Row = row;
            Number = number;
        }
    }
}
