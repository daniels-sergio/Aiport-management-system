using System;
using System.Collections.Generic;

class Baggage
{
    public int BaggageId { get; set; }
    public int BookingId { get; set; }
    public decimal Weight { get; set; }
    public string BaggageTag { get; set; }
    public string Status { get; set; }

    // Navigation Properties
    public Booking Booking { get; set; }
}
