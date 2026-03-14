using System;

namespace KumariCinemaSystem.Models
{
    public class Showtime
    {
        public int ShowtimeID { get; set; }
        public DateTime StartTime { get; set; }
        public int MovieID { get; set; }
        public int HallID { get; set; }
    }
}
