using System;
using System.Collections.Generic;

class Flight
{
    public int FlightId { get; set; }
    public string FlightNumber { get; set; }
    public string Origin { get; set; }
    public string Destination { get; set; }
    public DateTime DepartureTime { get; set; }
    public DateTime ArrivalTime { get; set; }
    public int Capacity { get; set; }
    public string Status { get; set; }
    public int CurrentOccupancy { get; set; }
    public int GateAgentId { get; set; }

    // Navigation Properties
    public User GateAgent { get; set; }
    public ICollection<Booking> Bookings { get; set; } = new List<Booking>();
    public ICollection<FlightLog> FlightLogs { get; set; } = new List<FlightLog>();
    public FlightAssignment FlightAssignment { get; set; }
}
