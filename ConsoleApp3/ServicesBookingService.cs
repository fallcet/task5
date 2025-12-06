using ConsoleApp.Models;
using ConsoleApp.Exceptions;

namespace ConsoleApp.Services
{
    public class BookingService
    {
        // Зберігаємо зайняті дати
        private readonly Dictionary<IRoom, List<(DateOnly Start, DateOnly End)>> _bookings =
            new Dictionary<IRoom, List<(DateOnly, DateOnly)>>();

        public void BookRoom(IRoom room, DateOnly startDate, DateOnly endDate)
        {
            try
            {
                if (!_bookings.ContainsKey(room))
                {
                    _bookings[room] = new List<(DateOnly, DateOnly)>();
                }

                // Перевірка чи дати перетинаються з існуючими бронюваннями
                foreach (var booking in _bookings[room])
                {
                    bool overlaps =
                        startDate < booking.End &&
                        endDate > booking.Start;

                    if (overlaps)
                        throw new RoomAlreadyBookedException(
                            $"Номер '{room.Name}' вже заброньований з {booking.Start} по {booking.End}");
                }

                // Якщо все ок – бронюємо
                _bookings[room].Add((startDate, endDate));

                Console.WriteLine(
                    $"Успішно заброньовано '{room.Name}' з {startDate} по {endDate}. " +
                    $"Ціна за добу: {room.PricePerNight} грн.");
            }
            catch (RoomAlreadyBookedException ex)
            {
                Console.WriteLine("❌ ПОМИЛКА бронювання: " + ex.Message);
            }
        }
    }
}
