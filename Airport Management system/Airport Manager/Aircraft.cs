using System;
using System.Collections.Generic;

class Aircraft
{
    public int AircraftId { get; set; }
    public string AircraftType { get; set; }
    public string RegistrationNumber { get; set; }
    public string Manufacturer { get; set; }
    public int Capacity { get; set; }
    public string Status { get; set; }

    // Navigation Properties
    public ICollection<FlightAssignment> FlightAssignments { get; set; } = new List<FlightAssignment>();
}
