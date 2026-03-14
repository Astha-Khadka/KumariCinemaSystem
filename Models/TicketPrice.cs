using System;

namespace KumariCinemaSystem.Models
{
    public class TicketPrice
    {
        public int PriceID { get; set; }
        public decimal Amount { get; set; }
        public string PriceType { get; set; }
        public int TheatreID { get; set; }
    }
}
