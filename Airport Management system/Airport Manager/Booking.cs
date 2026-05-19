using System;
using System.Collections.Generic;

class Booking
{
    public int BookingId { get; set; }
    public int FlightId { get; set; }
    public int PassengerId { get; set; }
    public string SeatNumber { get; set; }
    public string BookingStatus { get; set; }
    public DateTime BookingDate { get; set; }
    public DateTime CheckinTime { get; set; }
    public DateTime BoardingTime { get; set; }

    // Navigation Properties
    public Flight Flight { get; set; }
    public Passenger Passenger { get; set; }
    public ICollection<Baggage> Baggage { get; set; } = new List<Baggage>();
}
