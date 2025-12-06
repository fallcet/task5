namespace ConsoleApp.Models
{
    public class SuiteRoom : IRoom
    {
        public decimal PricePerNight { get; private set; }
        public int Capacity { get; private set; }
        public string Name { get; private set; }

        public SuiteRoom(decimal price, int capacity)
        {
            PricePerNight = price;
            Capacity = capacity;
            Name = "Suite Room";
        }
    }
}
