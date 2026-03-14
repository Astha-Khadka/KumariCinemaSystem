using System;

namespace KumariCinemaSystem.Models
{
    public class Seat
    {
        public int SeatID { get; set; }
        public int HallID { get; set; }
        public string SeatRow { get; set; }
        public int SeatNumber { get; set; }
        public string Status { get; set; }
    }
}
