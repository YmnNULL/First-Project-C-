namespace ConsoleApp1.Classes
{
    internal class Projector
    {
        public bool IsRunning { get; private set; }

        public void Start()
        {
            IsRunning = true;
            Console.WriteLine("Projector Started.");
        }

        public void Stop()
        {
            IsRunning = false;
            Console.WriteLine("Projector Stopped.");
        }
    }
}
