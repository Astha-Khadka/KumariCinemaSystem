using System;

namespace KumariCinemaSystem.Models
{
    public class Hall
    {
        public int HallID { get; set; }
        public string HallNumber { get; set; }
        public int Capacity { get; set; }
        public string Facilities { get; set; }
        public int TheatreID { get; set; }
    }
}
