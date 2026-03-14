using System;

namespace KumariCinemaSystem.Models
{
    public class Ticket
    {
        public int TicketID { get; set; }
        public int ShowtimeID { get; set; }
        public int UserID { get; set; }
        public DateTime BookingDate { get; set; }
        public int SeatNumber { get; set; }
        public decimal Price { get; set; }
        public decimal TotalPrice { get; set; }
        public string Status { get; set; }
    }
}
