using System;
using System.Collections.Generic;

class Crew
{
    public int CrewId { get; set; }
    public int UserId { get; set; }
    public string CrewType { get; set; }
    public string LicenseNumber { get; set; }
    public int YearsOfExperience { get; set; }
    public string Status { get; set; }

    // Navigation Properties
    public User User { get; set; }
    public ICollection<FlightAssignment> PilotAssignments { get; set; } = new List<FlightAssignment>();
    public ICollection<FlightAssignment> CoPilotAssignments { get; set; } = new List<FlightAssignment>();
}
