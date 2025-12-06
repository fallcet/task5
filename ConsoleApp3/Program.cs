using ConsoleApp.Models;
using ConsoleApp.Services;

internal class Program
{
    private static void Main(string[] args)
    {
        var bookingService = new BookingService();

        // Створюємо кімнати
        IRoom standardRoom = new StandardRoom(800, 2);
        IRoom suiteRoom = new SuiteRoom(1500, 4);

        // Успішне бронювання
        bookingService.BookRoom(standardRoom, new DateOnly(2025, 1, 10), new DateOnly(2025, 1, 12));

        // Друге бронювання на ті самі дати → виникне помилка
        bookingService.BookRoom(standardRoom, new DateOnly(2025, 1, 11), new DateOnly(2025, 1, 13));

        // Інший номер – успішно
        bookingService.BookRoom(suiteRoom, new DateOnly(2025, 1, 11), new DateOnly(2025, 1, 14));
    }
}
