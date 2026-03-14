using System;

namespace KumariCinemaSystem.Models
{
    public class Movie
    {
        public int MovieID { get; set; }
        public string Title { get; set; }
        public int Duration { get; set; }
        public string Language { get; set; }
        public string MovieType { get; set; }
    }
}
