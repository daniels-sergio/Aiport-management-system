using System;
using System.Collections.Generic;

class Passenger
{
    public int PassengerId { get; set; }
    public int UserId { get; set; }
    public string PassportNumber { get; set; }
    public DateTime DateOfBirth { get; set; }
    public string Nationality { get; set; }
    public string ContactNumber { get; set; }

    // Navigation Properties
    public User User { get; set; }
    public ICollection<Booking> Bookings { get; set; } = new List<Booking>();
}
