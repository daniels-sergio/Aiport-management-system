using System;
using System.Collections.Generic;
using System.Data;
using Microsoft.Data.SqlClient;

// Concrete implementation of IDataRepository using SQL Server
// This class contains all my queries to the database which is used for the application
class SqlDataRepository : IDataRepository
{
    private string _connectionString;

    public SqlDataRepository(string connectionString)
    {
        _connectionString = connectionString; //establishes the connection, constant variable
    }

    // Executes queries and stores them in a Data table, which stores data in rows or columns
    public DataTable ExecuteQuery(string query) //
    {
        try
        {
            using (SqlConnection conn = new SqlConnection(_connectionString)) // using the connection we established 
            {
                conn.Open(); //Sql adapter establishes the connection with the MSSQl database
                SqlDataAdapter adapter = new SqlDataAdapter(query, conn); //takes in the specific query and connection to the specific DB
                DataTable dt = new DataTable();
                adapter.Fill(dt);
                return dt;
            }
        }
        catch (SqlException ex) // Catches any issues with connecting, prints the necessary error message if there is any
        {
            Console.WriteLine($" Database error: {ex.Message}");
            if (ex.InnerException != null)
                Console.WriteLine($"  Details: {ex.InnerException.Message}");
            return new DataTable();
        }
        catch (Exception ex)
        {
            Console.WriteLine($" Unexpected error during query execution: {ex.Message}");
            return new DataTable();
        }
    }

    // Execute non-query command (INSERT, UPDATE, DELETE)
    public void ExecuteNonQuery(string query)
    {
        try
        {
            using (SqlConnection conn = new SqlConnection(_connectionString))
            {
                conn.Open();
                using (SqlCommand cmd = new SqlCommand(query, conn))
                {
                    cmd.ExecuteNonQuery();
                }
            }
        }
        catch (SqlException ex)
        {
            Console.WriteLine($" Database error: {ex.Message}");
            if (ex.InnerException != null)
                Console.WriteLine($"  Details: {ex.InnerException.Message}");
        }
        catch (Exception ex)
        {
            Console.WriteLine($" Unexpected error during query execution: {ex.Message}");
        }
    }

    // All the operations for users
    public User AuthenticateUser(string username, string password)
    {
        string query = $"SELECT UserId, Username, PasswordHash, Role, Email, FirstName, LastName FROM [User] WHERE Username = '{username}'";
        DataTable dt = ExecuteQuery(query);

        if (dt.Rows.Count == 0)
            return null;

        DataRow row = dt.Rows[0];
        string storedHash = row["PasswordHash"].ToString();

        // Verify password using SHA-256 hashing, its the most common algorithm hence I chose it
        if (!PasswordHasher.VerifyPassword(password, storedHash))
            return null;

        int userId = Convert.ToInt32(row["UserId"]);
        string role = row["Role"].ToString();
        string email = row["Email"].ToString();
        string firstName = row["FirstName"].ToString();
        string lastName = row["LastName"].ToString();

        if (role == "Administrator") // different operations based on users roles
            return new Admin(userId, username, password, email, firstName, lastName, this);
        else if (role == "Gate Agent")
            return new GateAgent(userId, username, password, email, firstName, lastName, this);

        return null;
    }

    public void AddUser(User user)
    {
        // Hashes the password before storing using SHA-256
        string hashedPassword = PasswordHasher.HashPassword(user.PasswordHash);
        string query = $"INSERT INTO [User] (Username, PasswordHash, Role, Email, FirstName, LastName) " +
                       $"VALUES ('{user.Username}', '{hashedPassword}', '{user.Role}', '{user.Email}', '{user.FirstName}', '{user.LastName}')";
        ExecuteNonQuery(query);
    }

    public User GetUserById(int userId)
    {
        string query = $"SELECT UserId, Username, PasswordHash, Role, Email, FirstName, LastName FROM [User] WHERE UserId = {userId}";
        DataTable dt = ExecuteQuery(query);

        if (dt.Rows.Count == 0)
            return null;

        DataRow row = dt.Rows[0];
        string username = row["Username"].ToString();
        string passwordHash = row["PasswordHash"].ToString();
        string role = row["Role"].ToString();
        string email = row["Email"].ToString();
        string firstName = row["FirstName"].ToString();
        string lastName = row["LastName"].ToString();

        if (role == "Administrator")
            return new Admin(userId, username, passwordHash, email, firstName, lastName, this);
        else if (role == "Gate Agent")
            return new GateAgent(userId, username, passwordHash, email, firstName, lastName, this);

        return null;
    }

    public List<User> GetAllUsers()
    {
        string query = "SELECT UserId, Username, PasswordHash, Role, Email, FirstName, LastName FROM [User]";
        DataTable dt = ExecuteQuery(query);
        List<User> users = new List<User>(); //Stores user objects in a list

        foreach (DataRow row in dt.Rows)
        {
            int userId = Convert.ToInt32(row["UserId"]);
            string username = row["Username"].ToString();
            string passwordHash = row["PasswordHash"].ToString();
            string role = row["Role"].ToString();
            string email = row["Email"].ToString();
            string firstName = row["FirstName"].ToString();
            string lastName = row["LastName"].ToString();

            User user = null;
            if (role == "Administrator")
                user = new Admin(userId, username, passwordHash, email, firstName, lastName, this);
            else if (role == "Gate Agent")
                user = new GateAgent(userId, username, passwordHash, email, firstName, lastName, this);

            if (user != null)
                users.Add(user);
        }

        return users;
    }

    public User GetUserByUsername(string username)
    {
        string query = $"SELECT UserId, Username, PasswordHash, Role, Email, FirstName, LastName FROM [User] WHERE Username = '{username}'";
        DataTable dt = ExecuteQuery(query);

        if (dt.Rows.Count == 0)
            return null;

        DataRow row = dt.Rows[0];
        int userId = Convert.ToInt32(row["UserId"]);
        string passwordHash = row["PasswordHash"].ToString();
        string role = row["Role"].ToString();
        string email = row["Email"].ToString();
        string firstName = row["FirstName"].ToString();
        string lastName = row["LastName"].ToString();

        if (role == "Administrator")
            return new Admin(userId, username, passwordHash, email, firstName, lastName, this);
        else if (role == "Gate Agent")
            return new GateAgent(userId, username, passwordHash, email, firstName, lastName, this);

        return null;
    }

    public void DeleteUser(int userId)
    {
        try
        {
            string query = $"DELETE FROM [User] WHERE UserId = {userId}";
            ExecuteNonQuery(query);
        }
        catch (Exception ex)
        {
            Console.WriteLine($" Error deleting user: {ex.Message}");
        }
    }

    // Operations for flights
    public void AddFlight(Flight flight)
    {
        string query = $"INSERT INTO Flight (FlightNumber, Origin, Destination, DepartureTime, ArrivalTime, Capacity, Status, CurrentOccupancy, GateAgentId) " +
                       $"VALUES ('{flight.FlightNumber}', '{flight.Origin}', '{flight.Destination}', '{flight.DepartureTime:yyyy-MM-dd HH:mm:ss}', " +
                       $"'{flight.ArrivalTime:yyyy-MM-dd HH:mm:ss}', {flight.Capacity}, '{flight.Status}', {flight.CurrentOccupancy}, {flight.GateAgentId})";
        ExecuteNonQuery(query);
    }

    public void UpdateFlight(Flight flight)
    {
        string query = $"UPDATE Flight SET Status = '{flight.Status}', CurrentOccupancy = {flight.CurrentOccupancy} WHERE FlightId = {flight.FlightId}";
        ExecuteNonQuery(query);
    }

    public Flight GetFlightById(int flightId)
    {
        string query = $"SELECT FlightId, FlightNumber, Origin, Destination, DepartureTime, ArrivalTime, Capacity, Status, CurrentOccupancy, GateAgentId FROM Flight WHERE FlightId = {flightId}";
        DataTable dt = ExecuteQuery(query);

        if (dt.Rows.Count == 0)
            return null;

        DataRow row = dt.Rows[0];
        return new Flight
        {
            FlightId = Convert.ToInt32(row["FlightId"]),
            FlightNumber = row["FlightNumber"].ToString(),
            Origin = row["Origin"].ToString(),
            Destination = row["Destination"].ToString(),
            DepartureTime = Convert.ToDateTime(row["DepartureTime"]),
            ArrivalTime = Convert.ToDateTime(row["ArrivalTime"]),
            Capacity = Convert.ToInt32(row["Capacity"]),
            Status = row["Status"].ToString(),
            CurrentOccupancy = Convert.ToInt32(row["CurrentOccupancy"]),
            GateAgentId = Convert.ToInt32(row["GateAgentId"])
        };
    }

    public List<Flight> GetAllFlights()
    {
        string query = "SELECT FlightId, FlightNumber, Origin, Destination, DepartureTime, ArrivalTime, Capacity, Status, CurrentOccupancy, GateAgentId FROM Flight";
        DataTable dt = ExecuteQuery(query);
        List<Flight> flights = new List<Flight>();

        foreach (DataRow row in dt.Rows)
        {
            flights.Add(new Flight
            {
                FlightId = Convert.ToInt32(row["FlightId"]),
                FlightNumber = row["FlightNumber"].ToString(),
                Origin = row["Origin"].ToString(),
                Destination = row["Destination"].ToString(),
                DepartureTime = Convert.ToDateTime(row["DepartureTime"]),
                ArrivalTime = Convert.ToDateTime(row["ArrivalTime"]),
                Capacity = Convert.ToInt32(row["Capacity"]),
                Status = row["Status"].ToString(),
                CurrentOccupancy = Convert.ToInt32(row["CurrentOccupancy"]),
                GateAgentId = Convert.ToInt32(row["GateAgentId"])
            });
        }

        return flights;
    }

    public List<Flight> GetFlightsByStatus(string status)
    {
        string query = $"SELECT FlightId, FlightNumber, Origin, Destination, DepartureTime, ArrivalTime, Capacity, Status, CurrentOccupancy, GateAgentId FROM Flight WHERE Status = '{status}'";
        DataTable dt = ExecuteQuery(query);
        List<Flight> flights = new List<Flight>();

        foreach (DataRow row in dt.Rows)
        {
            flights.Add(new Flight
            {
                FlightId = Convert.ToInt32(row["FlightId"]),
                FlightNumber = row["FlightNumber"].ToString(),
                Origin = row["Origin"].ToString(),
                Destination = row["Destination"].ToString(),
                DepartureTime = Convert.ToDateTime(row["DepartureTime"]),
                ArrivalTime = Convert.ToDateTime(row["ArrivalTime"]),
                Capacity = Convert.ToInt32(row["Capacity"]),
                Status = row["Status"].ToString(),
                CurrentOccupancy = Convert.ToInt32(row["CurrentOccupancy"]),
                GateAgentId = Convert.ToInt32(row["GateAgentId"])
            });
        }

        return flights;
    }

    // Passenger Operations
    public void AddPassenger(Passenger passenger)
    {
        string query = $"INSERT INTO Passenger (UserId, PassportNumber, DateOfBirth, Nationality, ContactNumber) " +
                       $"VALUES ({passenger.UserId}, '{passenger.PassportNumber}', '{passenger.DateOfBirth:yyyy-MM-dd}', '{passenger.Nationality}', '{passenger.ContactNumber}')";
        ExecuteNonQuery(query);
    }

    public Passenger GetPassengerById(int passengerId)
    {
        string query = $"SELECT PassengerId, UserId, PassportNumber, DateOfBirth, Nationality, ContactNumber FROM Passenger WHERE PassengerId = {passengerId}";
        DataTable dt = ExecuteQuery(query);

        if (dt.Rows.Count == 0)
            return null;

        DataRow row = dt.Rows[0];
        return new Passenger
        {
            PassengerId = Convert.ToInt32(row["PassengerId"]),
            UserId = Convert.ToInt32(row["UserId"]),
            PassportNumber = row["PassportNumber"].ToString(),
            DateOfBirth = Convert.ToDateTime(row["DateOfBirth"]),
            Nationality = row["Nationality"].ToString(),
            ContactNumber = row["ContactNumber"].ToString()
        };
    }

    public Passenger GetPassengerByPassport(string passportNumber)
    {
        string query = $"SELECT PassengerId, UserId, PassportNumber, DateOfBirth, Nationality, ContactNumber FROM Passenger WHERE PassportNumber = '{passportNumber}'";
        DataTable dt = ExecuteQuery(query);

        if (dt.Rows.Count == 0)
            return null;

        DataRow row = dt.Rows[0];
        return new Passenger
        {
            PassengerId = Convert.ToInt32(row["PassengerId"]),
            UserId = Convert.ToInt32(row["UserId"]),
            PassportNumber = row["PassportNumber"].ToString(),
            DateOfBirth = Convert.ToDateTime(row["DateOfBirth"]),
            Nationality = row["Nationality"].ToString(),
            ContactNumber = row["ContactNumber"].ToString()
        };
    }

    public List<Passenger> GetAllPassengers()
    {
        string query = "SELECT PassengerId, UserId, PassportNumber, DateOfBirth, Nationality, ContactNumber FROM Passenger";
        DataTable dt = ExecuteQuery(query);
        List<Passenger> passengers = new List<Passenger>();

        foreach (DataRow row in dt.Rows)
        {
            passengers.Add(new Passenger
            {
                PassengerId = Convert.ToInt32(row["PassengerId"]),
                UserId = Convert.ToInt32(row["UserId"]),
                PassportNumber = row["PassportNumber"].ToString(),
                DateOfBirth = Convert.ToDateTime(row["DateOfBirth"]),
                Nationality = row["Nationality"].ToString(),
                ContactNumber = row["ContactNumber"].ToString()
            });
        }

        return passengers;
    }

    // Booking Operations
    public void AddBooking(Booking booking)
    {   // If there is problems with the date time format it will just return null instead of an invalid value causing an error
        string checkinTimeValue = booking.CheckinTime == DateTime.MinValue ? "NULL" : $"'{booking.CheckinTime:yyyy-MM-dd HH:mm:ss}'";
        string boardingTimeValue = booking.BoardingTime == DateTime.MinValue ? "NULL" : $"'{booking.BoardingTime:yyyy-MM-dd HH:mm:ss}'";
        
        string query = $"INSERT INTO Booking (FlightId, PassengerId, SeatNumber, BookingStatus, BookingDate, CheckinTime, BoardingTime) " +
                       $"VALUES ({booking.FlightId}, {booking.PassengerId}, '{booking.SeatNumber}', '{booking.BookingStatus}', '{booking.BookingDate:yyyy-MM-dd HH:mm:ss}', " +
                       $"{checkinTimeValue}, {boardingTimeValue})";
        ExecuteNonQuery(query);
        
        // Update flight occupancy - adds one to the occupancy
        string updateOccupancyQuery = $"UPDATE Flight SET CurrentOccupancy = CurrentOccupancy + 1 WHERE FlightId = {booking.FlightId}";
        ExecuteNonQuery(updateOccupancyQuery);
    }

    public void UpdateBooking(Booking booking)
    {
        // Get the old booking status to determine if occupancy needs adjustment
        string getOldStatusQuery = $"SELECT BookingStatus, FlightId FROM Booking WHERE BookingId = {booking.BookingId}";
        DataTable dt = ExecuteQuery(getOldStatusQuery);
        if (dt.Rows.Count > 0)
        {
            string oldStatus = dt.Rows[0]["BookingStatus"].ToString();
            int flightId = Convert.ToInt32(dt.Rows[0]["FlightId"]);
            
            // If changing from non-cancelled to cancelled, decrease occupancy
            if (oldStatus != "Cancelled" && booking.BookingStatus == "Cancelled")
            {
                string decreaseOccupancyQuery = $"UPDATE Flight SET CurrentOccupancy = CurrentOccupancy - 1 WHERE FlightId = {flightId}";
                ExecuteNonQuery(decreaseOccupancyQuery);
            }
            // If changing from cancelled to non-cancelled, increase occupancy
            else if (oldStatus == "Cancelled" && booking.BookingStatus != "Cancelled")
            {
                string increaseOccupancyQuery = $"UPDATE Flight SET CurrentOccupancy = CurrentOccupancy + 1 WHERE FlightId = {flightId}";
                ExecuteNonQuery(increaseOccupancyQuery);
            }
        }
        
        string checkinTimeValue = booking.CheckinTime == DateTime.MinValue ? "NULL" : $"'{booking.CheckinTime:yyyy-MM-dd HH:mm:ss}'";
        string boardingTimeValue = booking.BoardingTime == DateTime.MinValue ? "NULL" : $"'{booking.BoardingTime:yyyy-MM-dd HH:mm:ss}'";
        
        string query = $"UPDATE Booking SET BookingStatus = '{booking.BookingStatus}', CheckinTime = {checkinTimeValue}, " +
                       $"BoardingTime = {boardingTimeValue} WHERE BookingId = {booking.BookingId}";
        ExecuteNonQuery(query);
    }

    public Booking GetBookingById(int bookingId)
    {
        string query = $"SELECT BookingId, FlightId, PassengerId, SeatNumber, BookingStatus, BookingDate, CheckinTime, BoardingTime FROM Booking WHERE BookingId = {bookingId}";
        DataTable dt = ExecuteQuery(query);

        if (dt.Rows.Count == 0)
            return null;

        DataRow row = dt.Rows[0];
        return new Booking
        {
            BookingId = Convert.ToInt32(row["BookingId"]),
            FlightId = Convert.ToInt32(row["FlightId"]),
            PassengerId = Convert.ToInt32(row["PassengerId"]),
            SeatNumber = row["SeatNumber"].ToString(),
            BookingStatus = row["BookingStatus"].ToString(),
            BookingDate = row["BookingDate"] != DBNull.Value ? Convert.ToDateTime(row["BookingDate"]) : DateTime.MinValue,
            CheckinTime = row["CheckinTime"] != DBNull.Value ? Convert.ToDateTime(row["CheckinTime"]) : DateTime.MinValue,
            BoardingTime = row["BoardingTime"] != DBNull.Value ? Convert.ToDateTime(row["BoardingTime"]) : DateTime.MinValue
        };
    }

    public List<Booking> GetBookingsByFlightId(int flightId)
    {
        string query = $"SELECT BookingId, FlightId, PassengerId, SeatNumber, BookingStatus, BookingDate, CheckinTime, BoardingTime FROM Booking WHERE FlightId = {flightId}";
        DataTable dt = ExecuteQuery(query);
        List<Booking> bookings = new List<Booking>();

        foreach (DataRow row in dt.Rows)
        {
            bookings.Add(new Booking
            {
                BookingId = Convert.ToInt32(row["BookingId"]),
                FlightId = Convert.ToInt32(row["FlightId"]),
                PassengerId = Convert.ToInt32(row["PassengerId"]),
                SeatNumber = row["SeatNumber"].ToString(),
                BookingStatus = row["BookingStatus"].ToString(),
                BookingDate = row["BookingDate"] != DBNull.Value ? Convert.ToDateTime(row["BookingDate"]) : DateTime.MinValue,
                CheckinTime = row["CheckinTime"] != DBNull.Value ? Convert.ToDateTime(row["CheckinTime"]) : DateTime.MinValue,
                BoardingTime = row["BoardingTime"] != DBNull.Value ? Convert.ToDateTime(row["BoardingTime"]) : DateTime.MinValue
            });
        }

        return bookings;
    }

    public List<Booking> GetBookingsByPassengerId(int passengerId)
    {
        string query = $"SELECT BookingId, FlightId, PassengerId, SeatNumber, BookingStatus, BookingDate, CheckinTime, BoardingTime FROM Booking WHERE PassengerId = {passengerId}";
        DataTable dt = ExecuteQuery(query);
        List<Booking> bookings = new List<Booking>();

        foreach (DataRow row in dt.Rows)
        {
            bookings.Add(new Booking
            {
                BookingId = Convert.ToInt32(row["BookingId"]),
                FlightId = Convert.ToInt32(row["FlightId"]),
                PassengerId = Convert.ToInt32(row["PassengerId"]),
                SeatNumber = row["SeatNumber"].ToString(),
                BookingStatus = row["BookingStatus"].ToString(),
                BookingDate = row["BookingDate"] != DBNull.Value ? Convert.ToDateTime(row["BookingDate"]) : DateTime.MinValue,
                CheckinTime = row["CheckinTime"] != DBNull.Value ? Convert.ToDateTime(row["CheckinTime"]) : DateTime.MinValue,
                BoardingTime = row["BoardingTime"] != DBNull.Value ? Convert.ToDateTime(row["BoardingTime"]) : DateTime.MinValue
            });
        }

        return bookings;
    }

    public int GetFlightOccupancy(int flightId)
    {
        string query = $"SELECT COUNT(*) as Count FROM Booking WHERE FlightId = {flightId} AND BookingStatus != 'Cancelled'";
        DataTable dt = ExecuteQuery(query);
        if (dt.Rows.Count > 0)
            return Convert.ToInt32(dt.Rows[0]["Count"]);
        return 0;
    }

    public bool IsFlightFull(int flightId)
    {
        Flight flight = GetFlightById(flightId);
        int occupancy = GetFlightOccupancy(flightId);
        return occupancy >= flight.Capacity;
    }

    // Crew Operations
    public void AddCrew(Crew crew)
    { //adds new staff to the users table
        string query = $"INSERT INTO Crew (UserId, CrewType, LicenseNumber, YearsOfExperience, Status) " +
                       $"VALUES ({crew.UserId}, '{crew.CrewType}', '{crew.LicenseNumber}', {crew.YearsOfExperience}, '{crew.Status}')";
        ExecuteNonQuery(query);
    }

    public Crew GetCrewById(int crewId)
    {
        string query = $"SELECT CrewId, UserId, CrewType, LicenseNumber, YearsOfExperience, Status FROM Crew WHERE CrewId = {crewId}";
        DataTable dt = ExecuteQuery(query);

        if (dt.Rows.Count == 0)
            return null;

        DataRow row = dt.Rows[0];
        return new Crew
        {
            CrewId = Convert.ToInt32(row["CrewId"]),
            UserId = Convert.ToInt32(row["UserId"]),
            CrewType = row["CrewType"].ToString(),
            LicenseNumber = row["LicenseNumber"].ToString(),
            YearsOfExperience = Convert.ToInt32(row["YearsOfExperience"]),
            Status = row["Status"].ToString()
        };
    }

    public List<Crew> GetCrewByType(string crewType)
    {
        string query = $"SELECT CrewId, UserId, CrewType, LicenseNumber, YearsOfExperience, Status FROM Crew WHERE CrewType = '{crewType}'";
        DataTable dt = ExecuteQuery(query);
        List<Crew> crews = new List<Crew>();

        foreach (DataRow row in dt.Rows)
        {
            crews.Add(new Crew
            {
                CrewId = Convert.ToInt32(row["CrewId"]),
                UserId = Convert.ToInt32(row["UserId"]),
                CrewType = row["CrewType"].ToString(),
                LicenseNumber = row["LicenseNumber"].ToString(),
                YearsOfExperience = Convert.ToInt32(row["YearsOfExperience"]),
                Status = row["Status"].ToString()
            });
        }

        return crews;
    }

    // Flight Assignment Operations
    public void AddFlightAssignment(FlightAssignment assignment)
    {
        string query = $"INSERT INTO FlightAssignment (FlightId, AircraftId, PilotId, CoPilotId, AssignedDate) " +
                       $"VALUES ({assignment.FlightId}, {assignment.AircraftId}, {assignment.PilotId}, {assignment.CoPilotId}, '{assignment.AssignedDate:yyyy-MM-dd HH:mm:ss}')";
        ExecuteNonQuery(query);
    }

    public FlightAssignment GetFlightAssignment(int flightId)
    {
        string query = $"SELECT AssignmentId, FlightId, AircraftId, PilotId, CoPilotId, AssignedDate FROM FlightAssignment WHERE FlightId = {flightId}";
        DataTable dt = ExecuteQuery(query);

        if (dt.Rows.Count == 0)
            return null;

        DataRow row = dt.Rows[0];
        return new FlightAssignment
        {
            AssignmentId = Convert.ToInt32(row["AssignmentId"]),
            FlightId = Convert.ToInt32(row["FlightId"]),
            AircraftId = Convert.ToInt32(row["AircraftId"]),
            PilotId = Convert.ToInt32(row["PilotId"]),
            CoPilotId = Convert.ToInt32(row["CoPilotId"]),
            AssignedDate = Convert.ToDateTime(row["AssignedDate"])
        };
    }

    // Baggage Operations
    public void AddBaggage(Baggage baggage)
    {
        string query = $"INSERT INTO Baggage (BookingId, Weight, BaggageTag, Status) " +
                       $"VALUES ({baggage.BookingId}, {baggage.Weight}, '{baggage.BaggageTag}', '{baggage.Status}')";
        ExecuteNonQuery(query);
    }

    public List<Baggage> GetBaggageByBookingId(int bookingId)
    {
        string query = $"SELECT BaggageId, BookingId, Weight, BaggageTag, Status FROM Baggage WHERE BookingId = {bookingId}";
        DataTable dt = ExecuteQuery(query);
        List<Baggage> baggages = new List<Baggage>();

        foreach (DataRow row in dt.Rows)
        {
            baggages.Add(new Baggage
            {
                BaggageId = Convert.ToInt32(row["BaggageId"]),
                BookingId = Convert.ToInt32(row["BookingId"]),
                Weight = Convert.ToDecimal(row["Weight"]),
                BaggageTag = row["BaggageTag"].ToString(),
                Status = row["Status"].ToString()
            });
        }

        return baggages;
    }

    // Airport operations
    public List<Airport> GetAllAirports()
    {
        string query = "SELECT AirportId, AirportCode, AirportName, City, Country FROM Airport";
        DataTable dt = ExecuteQuery(query);
        List<Airport> airports = new List<Airport>();

        foreach (DataRow row in dt.Rows)
        {
            airports.Add(new Airport
            {
                AirportId = Convert.ToInt32(row["AirportId"]),
                AirportCode = row["AirportCode"].ToString(),
                AirportName = row["AirportName"].ToString(),
                City = row["City"].ToString(),
                Country = row["Country"].ToString()
            });
        }
        return airports;
    }

    public Airport GetAirportByCode(string airportCode)
    {
        string query = $"SELECT AirportId, AirportCode, AirportName, City, Country FROM Airport WHERE AirportCode = '{airportCode}'";
        DataTable dt = ExecuteQuery(query);

        if (dt.Rows.Count == 0)
            return null;

        DataRow row = dt.Rows[0];
        return new Airport
        {
            AirportId = Convert.ToInt32(row["AirportId"]),
            AirportCode = row["AirportCode"].ToString(),
            AirportName = row["AirportName"].ToString(),
            City = row["City"].ToString(),
            Country = row["Country"].ToString()
        };
    }

    // AuditLog operations
    public void AddAuditLog(AuditLog log)
    {
        string query = $"INSERT INTO AuditLog (UserId, Action, TableName, RecordId, OldValues, NewValues, Timestamp) " +
                       $"VALUES ({log.UserId}, '{log.Action}', '{log.TableName}', {log.RecordId}, '{log.OldValues}', '{log.NewValues}', '{DateTime.Now:yyyy-MM-dd HH:mm:ss}')";
        ExecuteNonQuery(query);
    }

    public List<AuditLog> GetAuditLogsByTable(string tableName)
    {
        string query = $"SELECT AuditId, UserId, Action, TableName, RecordId, OldValues, NewValues, Timestamp FROM AuditLog WHERE TableName = '{tableName}' ORDER BY Timestamp DESC";
        DataTable dt = ExecuteQuery(query);
        List<AuditLog> logs = new List<AuditLog>();

        foreach (DataRow row in dt.Rows)
        {
            logs.Add(new AuditLog
            {
                AuditId = Convert.ToInt32(row["AuditId"]),
                UserId = Convert.ToInt32(row["UserId"]),
                Action = row["Action"].ToString(),
                TableName = row["TableName"].ToString(),
                RecordId = Convert.ToInt32(row["RecordId"]),
                OldValues = row["OldValues"].ToString(),
                NewValues = row["NewValues"].ToString(),
                Timestamp = Convert.ToDateTime(row["Timestamp"])
            });
        }
        return logs;
    }

    public List<AuditLog> GetAllAuditLogs()
    {
        string query = "SELECT AuditId, UserId, Action, TableName, RecordId, OldValues, NewValues, Timestamp FROM AuditLog ORDER BY Timestamp DESC";
        DataTable dt = ExecuteQuery(query);
        List<AuditLog> logs = new List<AuditLog>();

        foreach (DataRow row in dt.Rows)
        {
            logs.Add(new AuditLog
            {
                AuditId = Convert.ToInt32(row["AuditId"]),
                UserId = Convert.ToInt32(row["UserId"]),
                Action = row["Action"].ToString(),
                TableName = row["TableName"].ToString(),
                RecordId = Convert.ToInt32(row["RecordId"]),
                OldValues = row["OldValues"].ToString(),
                NewValues = row["NewValues"].ToString(),
                Timestamp = Convert.ToDateTime(row["Timestamp"])
            });
        }
        return logs;
    }
}
