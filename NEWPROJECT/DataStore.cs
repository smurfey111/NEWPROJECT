using System;
using System.Collections.Generic;

namespace NEWPROJECT
{
    public static class DataStore
    {
        // Guests
        public static List<Guest> Guests = new List<Guest>();

        // Reservations
        public static List<ReservationData> Reservations = new List<ReservationData>();

        // Rooms
        public static List<Room> Rooms = new List<Room>();
    }

    public class Guest
    {
        public string GuestId { get; set; }
        public string FullName { get; set; }
        public string Address { get; set; }
        public string ContactNo { get; set; }
    }

    public class ReservationData
    {
        public string Guest { get; set; }
        public string Room { get; set; }
        public DateTime CheckIn { get; set; }
        public DateTime CheckOut { get; set; }
    }

    public class Room
    {
        public string Number { get; set; }
        public string Type { get; set; }
        public decimal Rate { get; set; }
        public string Status { get; set; }
    }
}
