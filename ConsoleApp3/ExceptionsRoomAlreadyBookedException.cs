using System;

namespace ConsoleApp.Exceptions
{
    public class RoomAlreadyBookedException : Exception
    {
        public RoomAlreadyBookedException(string message) : base(message) { }
    }
}
