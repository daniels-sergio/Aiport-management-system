using System;
using System.Collections.Generic;

class FlightLog
{
    public int LogId { get; set; }
    public int FlightId { get; set; }
    public string Action { get; set; }
    public int PerformedBy { get; set; }
    public DateTime PerformedAt { get; set; }
    public string Details { get; set; }

    // Navigation Properties
    public Flight Flight { get; set; }
    public User User { get; set; }
}
