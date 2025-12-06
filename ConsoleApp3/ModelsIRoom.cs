namespace ConsoleApp.Models
{
    public interface IRoom
    {
        decimal PricePerNight { get; }
        int Capacity { get; }
        string Name { get; }
    }
}
