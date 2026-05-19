using System;
using System.Collections.Generic;
using System.Data;

//Interface separating business logic from database logic showing abstraction
interface IDataRepository //in essence holds all the methods for the different classes and users
{
    // User operations - common for gateagents and admins
    User AuthenticateUser(string username, string password);
    void AddUser(User user);
    User GetUserById(int userId);
    List<User> GetAllUsers();
    User GetUserByUsername(string username);
    void DeleteUser(int userId);

    // Flight operations
    void AddFlight(Flight flight);
    void UpdateFlight(Flight flight);
    Flight GetFlightById(int flightId);
    List<Flight> GetAllFlights();
    List<Flight> GetFlightsByStatus(string status);

    // Passenger operations
    void AddPassenger(Passenger passenger);
    Passenger GetPassengerById(int passengerId);
    Passenger GetPassengerByPassport(string passportNumber);
    List<Passenger> GetAllPassengers();

    // Booking operations
    void AddBooking(Booking booking);
    void UpdateBooking(Booking booking);
    Booking GetBookingById(int bookingId);
    List<Booking> GetBookingsByFlightId(int flightId);
    List<Booking> GetBookingsByPassengerId(int passengerId);
    int GetFlightOccupancy(int flightId);
    bool IsFlightFull(int flightId);

    // Crew operations
    void AddCrew(Crew crew);
    Crew GetCrewById(int crewId);
    List<Crew> GetCrewByType(string crewType);

    // Flight Assignment operations
    void AddFlightAssignment(FlightAssignment assignment);
    FlightAssignment GetFlightAssignment(int flightId);

    // Baggage operations
    void AddBaggage(Baggage baggage);
    List<Baggage> GetBaggageByBookingId(int bookingId);

    // Airport operations
    List<Airport> GetAllAirports();
    Airport GetAirportByCode(string airportCode);

    // AuditLog operations
    void AddAuditLog(AuditLog log);
    List<AuditLog> GetAuditLogsByTable(string tableName);
    List<AuditLog> GetAllAuditLogs();

    // Utility methods
    DataTable ExecuteQuery(string query);
    void ExecuteNonQuery(string query);
}
