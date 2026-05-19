using System;
using System.Collections.Generic;
using System.Linq;

// Helper class for displaying tabular data in console
static class TableEngine
{
    
    /// Displays a list of flights in a formatted table
   
    public static void DisplayFlightsTable(List<Flight> flights)
    {
        if (flights == null || flights.Count == 0)
        {
            Console.WriteLine("No flights to display.");
            return;
        }

        // Column widths
        int colId = 6;
        int colFlight = 12;
        int colOrigin = 10;
        int colDest = 10;
        int colDept = 18;
        int colStatus = 12;
        int colOccup = 10;

        // Header
        Console.WriteLine("+" + new string('─', colId) + "+" + new string('─', colFlight) + "+" + 
                         new string('─', colOrigin) + "+" + new string('─', colDest) + "+" + 
                         new string('─', colDept) + "+" + new string('─', colStatus) + "+" + 
                         new string('─', colOccup) + "+");

        Console.WriteLine("| " + "ID".PadRight(colId - 2) + " | " + "Flight".PadRight(colFlight - 2) + " | " + 
                         "Origin".PadRight(colOrigin - 2) + " | " + "Dest.".PadRight(colDest - 2) + " | " + 
                         "Departure".PadRight(colDept - 2) + " | " + "Status".PadRight(colStatus - 2) + " | " + 
                         "Occupancy".PadRight(colOccup - 2) + " |");

        Console.WriteLine("+" + new string('─', colId) + "+" + new string('─', colFlight) + "+" + 
                         new string('─', colOrigin) + "+" + new string('─', colDest) + "+" + 
                         new string('─', colDept) + "+" + new string('─', colStatus) + "+" + 
                         new string('─', colOccup) + "+");

        // Data rows
        foreach (var flight in flights)
        {
            string occupancy = $"{flight.CurrentOccupancy}/{flight.Capacity}";
            string departure = flight.DepartureTime.ToString("MM/dd HH:mm");

            Console.WriteLine("| " + flight.FlightId.ToString().PadRight(colId - 2) + " | " + 
                             flight.FlightNumber.PadRight(colFlight - 2) + " | " + 
                             flight.Origin.PadRight(colOrigin - 2) + " | " + 
                             flight.Destination.PadRight(colDest - 2) + " | " + 
                             departure.PadRight(colDept - 2) + " | " + 
                             flight.Status.PadRight(colStatus - 2) + " | " + 
                             occupancy.PadRight(colOccup - 2) + " |");
        }

        // Footer
        Console.WriteLine("└" + new string('─', colId) + "┴" + new string('─', colFlight) + "┴" + 
                         new string('─', colOrigin) + "┴" + new string('─', colDest) + "┴" + 
                         new string('─', colDept) + "┴" + new string('─', colStatus) + "┴" + 
                         new string('─', colOccup) + "┘");
    }

    
    /// Displays passenger manifest for a specific flight
   
    public static void DisplayPassengerManifestTable(List<Booking> bookings, IDataRepository repository)
    {
        if (bookings == null || bookings.Count == 0)
        {
            Console.WriteLine("No passengers booked on this flight.");
            return;
        }

        // Column widths
        int colBooking = 8;
        int colPassport = 18;
        int colSeat = 6;
        int colStatus = 12;
        int colCheckin = 12;

        // Header
        Console.WriteLine("+" + new string('─', colBooking) + "+" + new string('─', colPassport) + "+" + 
                         new string('─', colSeat) + "+" + new string('─', colStatus) + "+" + 
                         new string('─', colCheckin) + "+");

        Console.WriteLine("| " + "Booking".PadRight(colBooking - 2) + " | " + "Passport".PadRight(colPassport - 2) + " | " + 
                         "Seat".PadRight(colSeat - 2) + " | " + "Status".PadRight(colStatus - 2) + " | " + 
                         "Check-in".PadRight(colCheckin - 2) + " |");

        Console.WriteLine("+" + new string('─', colBooking) + "+" + new string('─', colPassport) + "+" + 
                         new string('─', colSeat) + "+" + new string('─', colStatus) + "+" + 
                         new string('─', colCheckin) + "+");

        // Data rows
        foreach (var booking in bookings)
        {
            Passenger passenger = repository.GetPassengerById(booking.PassengerId);
            if (passenger == null)
            {
                Console.WriteLine("| " + booking.BookingId.ToString().PadRight(colBooking - 2) + " | " + 
                                 "N/A".PadRight(colPassport - 2) + " | " + 
                                 booking.SeatNumber.PadRight(colSeat - 2) + " | " + 
                                 booking.BookingStatus.PadRight(colStatus - 2) + " | " + 
                                 "N/A".PadRight(colCheckin - 2) + " |");
                continue;
            }

            string checkinStatus = booking.CheckinTime != DateTime.MinValue ? booking.CheckinTime.ToString("HH:mm") : "Pending";

            Console.WriteLine("| " + booking.BookingId.ToString().PadRight(colBooking - 2) + " | " + 
                             passenger.PassportNumber.PadRight(colPassport - 2) + " | " + 
                             booking.SeatNumber.PadRight(colSeat - 2) + " | " + 
                             booking.BookingStatus.PadRight(colStatus - 2) + " | " + 
                             checkinStatus.PadRight(colCheckin - 2) + " |");
        }

        // Footer
        Console.WriteLine("└" + new string('─', colBooking) + "┴" + new string('─', colPassport) + "┴" + 
                         new string('─', colSeat) + "┴" + new string('─', colStatus) + "┴" + 
                         new string('─', colCheckin) + "┘");
    }

    
    // Displays a generic table from a list of objects
   
    public static void DisplayPassengersTable(List<Passenger> passengers, IDataRepository repository)
    {
        if (passengers == null || passengers.Count == 0)
        {
            Console.WriteLine("No passengers to display.");
            return;
        }

        // Column widths
        int colId = 8;
        int colName = 20;
        int colPassport = 12;
        int colNationality = 12;
        int colContact = 14;

        // Header with formatting to display the data neatly
        Console.WriteLine("+" + new string('─', colId) + "+" + new string('─', colName) + "+" + 
                         new string('─', colPassport) + "+" + new string('─', colNationality) + "+" + 
                         new string('─', colContact) + "+");

        Console.WriteLine("| " + "ID".PadRight(colId - 2) + " | " + "Name".PadRight(colName - 2) + " | " + 
                         "Passport".PadRight(colPassport - 2) + " | " + "Nationality".PadRight(colNationality - 2) + " | " + 
                         "Contact".PadRight(colContact - 2) + " |");

        Console.WriteLine("+" + new string('─', colId) + "+" + new string('─', colName) + "+" + 
                         new string('─', colPassport) + "+" + new string('─', colNationality) + "+" + 
                         new string('─', colContact) + "+");

        // Data rows
        foreach (var passenger in passengers) //loops through all the stored passengers
        {
            User user = repository.GetUserById(passenger.UserId);
            string name = user.GetDisplayName();

            Console.WriteLine("| " + passenger.PassengerId.ToString().PadRight(colId - 2) + " | " + 
                             name.PadRight(colName - 2) + " | " + 
                             passenger.PassportNumber.PadRight(colPassport - 2) + " | " + 
                             passenger.Nationality.PadRight(colNationality - 2) + " | " + 
                             passenger.ContactNumber.PadRight(colContact - 2) + " |");
        }

        // Footer
        Console.WriteLine("└" + new string('─', colId) + "┴" + new string('─', colName) + "┴" + 
                         new string('─', colPassport) + "┴" + new string('─', colNationality) + "┴" + 
                         new string('─', colContact) + "┘");
    }
}
