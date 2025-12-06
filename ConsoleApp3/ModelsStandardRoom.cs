namespace ConsoleApp.Models
{
    public class StandardRoom : IRoom
    {
        public decimal PricePerNight { get; private set; }
        public int Capacity { get; private set; }
        public string Name { get; private set; }

        public StandardRoom(decimal price, int capacity)
        {
            PricePerNight = price;
            Capacity = capacity;
            Name = "Standard Room";
        }
    }
}
