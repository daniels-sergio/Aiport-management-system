using System;
using System.Collections.Generic;

class FlightAssignment
{
    public int AssignmentId { get; set; }
    public int FlightId { get; set; }
    public int AircraftId { get; set; }
    public int PilotId { get; set; }
    public int CoPilotId { get; set; }
    public DateTime AssignedDate { get; set; }

    // Navigation Properties
    public Flight Flight { get; set; }
    public Aircraft Aircraft { get; set; }
    public Crew Pilot { get; set; }
    public Crew CoPilot { get; set; }
}
