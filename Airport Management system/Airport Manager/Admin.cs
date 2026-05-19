using System;
using System.Collections.Generic;
using System.Linq;

// Admin class inheriting from User
class Admin : User
{
    private IDataRepository _repository;

    public Admin(int userId, string username, string passwordHash, string email, string firstName, string lastName, IDataRepository repository = null)
        : base(userId, username, passwordHash, "Administrator", email, firstName, lastName)
    {
        _repository = repository;
    }

    // Polymorphic implementation for Admin
    public override void DisplayDashboard()
    {
        bool running = true;
        while (running)
        {
            try //Try catch block for any issue we run into
            {
                Console.Clear();
                Console.WriteLine($"+--------------------------------------------+");
                Console.WriteLine($"║     Admin Dashboard                        ║");
                Console.WriteLine($"║    Welcome, {GetDisplayName()}║"); //Pad right just for formatting
                Console.WriteLine($"+--------------------------------------------+");
                Console.WriteLine();
                Console.WriteLine("1. Manage Flights");
                Console.WriteLine("2. View System Overview");
                Console.WriteLine("3. Manage Staff");
                Console.WriteLine("4. Book Passengers");
                Console.WriteLine("5. View Audit Logs");
                Console.WriteLine("6. Logout");
                Console.WriteLine();

                string choice = InputValidator.GetMenuChoice(6);
                switch (choice)
                {
                    case "1":
                        ManageFlights();
                        break;
                    case "2":
                        ViewSystemOverview();
                        break;
                    case "3":
                        ManageStaff();
                        break;
                    case "4":
                        BookPassengers();
                        break;
                    case "5":
                        ViewAuditLogs();
                        break;
                    case "6":
                        running = false;
                        break;
                }
            }
            catch (Exception ex)
            {
                Console.WriteLine($" An error occurred: {ex.Message}");
                Console.WriteLine("Press any key to continue...");
                Console.ReadKey();
            }
        }
    }

    private void ManageFlights()
    {
        bool managing = true;
        while (managing)
        {
            try
            {
                Console.Clear();
                Console.WriteLine("+--------------------------------------------+");
                Console.WriteLine("|     Manage Flights                         |");
                Console.WriteLine("+--------------------------------------------+");
                Console.WriteLine();
                Console.WriteLine("1. Add New Flight");
                Console.WriteLine("2. View All Flights");
                Console.WriteLine("3. Update Flight Status");
                Console.WriteLine("4. Back");
                Console.WriteLine();

                string choice = InputValidator.GetMenuChoice(4);
                switch (choice)
                {
                    case "1":
                        AddNewFlight();
                        break;
                    case "2":
                        ViewAllFlights();
                        break;
                    case "3":
                        UpdateFlightStatus();
                        break;
                    case "4":
                        managing = false;
                        break;
                }
            }
            catch (Exception ex)
            {
                Console.WriteLine($" An error occurred: {ex.Message}");
                Console.WriteLine("Press any key to continue...");
                Console.ReadKey();
            }
        }
    }

    private void AddNewFlight()
    {
        if (_repository == null)
        {
            Console.WriteLine(" Database connection error.");
            Console.ReadKey();
            return;
        }

        try
        {
            Console.Clear();
            Console.WriteLine("+--------------------------------------------+");
            Console.WriteLine("|     Add New Flight                         |");
            Console.WriteLine("+--------------------------------------------+");
            Console.WriteLine();

            // Get all airports for validation
            List<Airport> airports = _repository.GetAllAirports();
            if (airports.Count == 0)
            {
                Console.WriteLine(" No airports available in the system.");
                Console.ReadKey();
                return;
            }

            // Display available airports
            Console.WriteLine("Available Airports:");
            for (int i = 0; i < airports.Count; i++)
            {
                Console.WriteLine($"{i + 1}. {airports[i].AirportCode} - {airports[i].AirportName} ({airports[i].City})");
            }

            Console.WriteLine();
            int originChoice = InputValidator.GetIntInput("Select origin airport number: ", 1, airports.Count);
            Airport originAirport = airports[originChoice - 1];

            Console.WriteLine();
            int destinationChoice = InputValidator.GetIntInput("Select destination airport number: ", 1, airports.Count);
            Airport destinationAirport = airports[destinationChoice - 1];

            // Validate that origin and destination are different
            if (originAirport.AirportCode == destinationAirport.AirportCode)
            {
                Console.WriteLine(" Origin and destination airports cannot be the same.");
                Console.ReadKey();
                return;
            }

            Console.WriteLine();
            string flightNumber = InputValidator.GetStringInput("Enter Flight Number (e.g., SF102): ", 10);

            //Formatting for departure and arrival times
            DateTime departureTime = InputValidator.GetDateTimeInput("Enter Departure Time (yyyy-MM-dd HH:mm): ");
            DateTime arrivalTime = InputValidator.GetDateTimeInput("Enter Arrival Time (yyyy-MM-dd HH:mm): ");
            int capacity = InputValidator.GetIntInput("Enter Aircraft Capacity: ", 50, 500);

            if (arrivalTime <= departureTime)
            {
                Console.WriteLine(" Arrival time must be after departure time. Please try again.");
                Console.ReadKey();
                return;
            }

            Flight newFlight = new Flight
            {
                FlightNumber = flightNumber,
                Origin = originAirport.AirportCode,
                Destination = destinationAirport.AirportCode,
                DepartureTime = departureTime,
                ArrivalTime = arrivalTime,
                Capacity = capacity,
                Status = "Scheduled",
                CurrentOccupancy = 0,
                GateAgentId = 1
            };

            _repository.AddFlight(newFlight);

            // Log the flight creation in audit log
            AuditLog auditLog = new AuditLog
            {
                UserId = UserId,
                Action = "CREATE",
                TableName = "Flight",
                RecordId = newFlight.FlightId,
                OldValues = "-",
                NewValues = $"FlightNumber={flightNumber}, Origin={originAirport.AirportCode}, Destination={destinationAirport.AirportCode}, Capacity={capacity}",
                Timestamp = DateTime.Now
            };
            _repository.AddAuditLog(auditLog);

            Console.WriteLine("\n✓ Flight added successfully!");
            Console.WriteLine($"  Flight Number: {flightNumber}");
            Console.WriteLine($"  Route: {originAirport.AirportCode} → {destinationAirport.AirportCode}");
            Console.WriteLine($"  Capacity: {capacity} seats");
            Console.WriteLine("Press any key to continue...");
            Console.ReadKey();
        }
        catch (Exception ex)
        {
            Console.WriteLine($" Error adding flight: {ex.Message}");
            Console.WriteLine("Press any key to continue...");
            Console.ReadKey();
        }
    }

    private void ViewAllFlights()
    {
        if (_repository == null)
        {
            Console.WriteLine(" Database connection error.");
            Console.ReadKey();
            return;
        }

        try
        {
            Console.Clear();
            List<Flight> flights = _repository.GetAllFlights();

            if (flights.Count == 0)
            {
                Console.WriteLine("No flights found.");
                Console.WriteLine("Press any key to continue...");
                Console.ReadKey();
                return;
            }

            TableEngine.DisplayFlightsTable(flights);
            Console.WriteLine("\nPress any key to continue...");
            Console.ReadKey();
        }
        catch (Exception ex)
        {
            Console.WriteLine($" Error retrieving flights: {ex.Message}");
            Console.WriteLine("Press any key to continue...");
            Console.ReadKey();
        }
    }

    private void UpdateFlightStatus()
    {
        if (_repository == null)
        {
            Console.WriteLine(" Database connection error.");
            Console.ReadKey();
            return;
        }

        try
        {
            Console.Clear();
            Console.WriteLine("+--------------------------------------------+");
            Console.WriteLine("║     Update Flight Status                   ║");
            Console.WriteLine("+--------------------------------------------+");
            Console.WriteLine();

            int flightId = InputValidator.GetIntInput("Enter Flight ID: ", 1, int.MaxValue);

            Flight flight = _repository.GetFlightById(flightId);
            if (flight == null)
            {
                Console.WriteLine(" Flight not found. Please try again.");
                Console.ReadKey();
                return;
            }

            Console.WriteLine($"\nCurrent Flight: {flight.FlightNumber}");
            Console.WriteLine($"Current Status: {flight.Status}");
            Console.WriteLine();
            Console.WriteLine("1. Scheduled");
            Console.WriteLine("2. Boarding");
            Console.WriteLine("3. Departed");
            Console.WriteLine("4. Landed");
            Console.WriteLine();

            string statusChoice = InputValidator.GetMenuChoice(4);

            string newStatus = statusChoice switch
            {
                "1" => "Scheduled",
                "2" => "Boarding",
                "3" => "Departed",
                "4" => "Landed",
                _ => flight.Status
            };

            if (newStatus == flight.Status)
            {
                Console.WriteLine(" Same status selected. No changes made.");
                Console.ReadKey();
                return;
            }

            string oldStatus = flight.Status;
            flight.Status = newStatus;
            _repository.UpdateFlight(flight);

            // Log the flight status update in audit log
            AuditLog auditLog = new AuditLog
            {
                UserId = UserId,
                Action = "UPDATE",
                TableName = "Flight",
                RecordId = flight.FlightId,
                OldValues = $"Status={oldStatus}",
                NewValues = $"Status={newStatus}",
                Timestamp = DateTime.Now
            };
            _repository.AddAuditLog(auditLog);

            Console.WriteLine("✓ Flight status updated successfully!");
            Console.WriteLine("Press any key to continue...");
            Console.ReadKey();
        }
        catch (Exception ex)
        {
            Console.WriteLine($" Error updating flight status: {ex.Message}");
            Console.WriteLine("Press any key to continue...");
            Console.ReadKey();
        }
    }

    private void ViewSystemOverview()
    {
        if (_repository == null)
        {
            Console.WriteLine(" Database connection error.");
            Console.ReadKey();
            return;
        }

        try
        {
            Console.Clear();
            Console.WriteLine("+--------------------------------------------+");
            Console.WriteLine("║     System Overview                        ║");
            Console.WriteLine("+--------------------------------------------+");
            Console.WriteLine();

            List<Flight> flights = _repository.GetAllFlights();
            List<Passenger> passengers = _repository.GetAllPassengers();

            Console.WriteLine($"Total Flights: {flights.Count}");
            Console.WriteLine($"Total Passengers: {passengers.Count}");
            Console.WriteLine();
            Console.WriteLine("Flight Status Distribution:");
            Console.WriteLine($"  Scheduled: {flights.FindAll(f => f.Status == "Scheduled").Count}");
            Console.WriteLine($"  Boarding: {flights.FindAll(f => f.Status == "Boarding").Count}");
            Console.WriteLine($"  Departed: {flights.FindAll(f => f.Status == "Departed").Count}");
            Console.WriteLine($"  Landed: {flights.FindAll(f => f.Status == "Landed").Count}");

            Console.WriteLine("\nPress any key to continue...");
            Console.ReadKey();
        }
        catch (Exception ex)
        {
            Console.WriteLine($" Error loading system overview: {ex.Message}");
            Console.WriteLine("Press any key to continue...");
            Console.ReadKey();
        }
    }

    private void ManageStaff()
    {
        if (_repository == null)
        {
            Console.WriteLine(" Database connection error.");
            Console.ReadKey();
            return;
        }

        bool managing = true;
        while (managing)
        {
            try
            {
                Console.Clear();
                Console.WriteLine("+--------------------------------------------+");
                Console.WriteLine("║     Manage Staff                           ║");
                Console.WriteLine("+--------------------------------------------+");
                Console.WriteLine();
                Console.WriteLine("1. Create New Staff Member");
                Console.WriteLine("2. View All Staff");
                Console.WriteLine("3. Delete Staff Member");
                Console.WriteLine("4. Back");
                Console.WriteLine();

                string choice = InputValidator.GetMenuChoice(4);
                switch (choice)
                {
                    case "1":
                        CreateStaffMember();
                        break;
                    case "2":
                        ViewAllStaff();
                        break;
                    case "3":
                        DeleteStaffMember();
                        break;
                    case "4":
                        managing = false;
                        break;
                }
            }
            catch (Exception ex)
            {
                Console.WriteLine($" An error occurred: {ex.Message}");
                Console.WriteLine("Press any key to continue...");
                Console.ReadKey();
            }
        }
    }

    private void CreateStaffMember()
    {
        try
        {
            Console.Clear();
            Console.WriteLine("+--------------------------------------------+");
            Console.WriteLine("║     Create New Staff Member                ║");
            Console.WriteLine("+--------------------------------------------+");
            Console.WriteLine();

            // Get username with uniqueness validation
            string username = "";
            bool usernameValid = false;
            while (!usernameValid)
            {
                username = InputValidator.GetStringInput("Enter Username: ", 50);
                User existingUser = _repository.GetUserByUsername(username);
                if (existingUser != null)
                {
                    Console.WriteLine(" Username already exists. Please choose a different one.");
                }
                else
                {
                    usernameValid = true;
                }
            }

            // Get password with validation
            string password = "";
            bool passwordValid = false;
            while (!passwordValid)
            {
                password = InputValidator.GetStringInput("Enter Password (minimum 6 characters): ", 100);
                if (password.Length < 6)
                {
                    Console.WriteLine(" Password must be at least 6 characters long.");
                }
                else
                {
                    passwordValid = true;
                }
            }

            // Select role
            Console.WriteLine();
            Console.WriteLine("Select Role:");
            Console.WriteLine("1. Administrator");
            Console.WriteLine("2. Gate Agent");
            Console.WriteLine();

            string roleChoice = InputValidator.GetMenuChoice(2);
            string role = roleChoice == "1" ? "Administrator" : "Gate Agent";

            // Get staff details
            string firstName = InputValidator.GetStringInput("Enter First Name: ", 50);
            string lastName = InputValidator.GetStringInput("Enter Last Name: ", 50);
            string email = InputValidator.GetEmailInput("Enter Email Address: ");

            // Create user based on role
            User newUser = role == "Administrator" 
                ? new Admin(0, username, password, email, firstName, lastName, _repository) as User
                : new GateAgent(0, username, password, email, firstName, lastName, _repository) as User;

            // Add user to repository (password will be hashed)
            _repository.AddUser(newUser);
            
            Console.WriteLine("\n✓ Staff member created successfully!");
            Console.WriteLine($"  Username: {username}");
            Console.WriteLine($"  Role: {role}");
            Console.WriteLine($"  Email: {email}");
            Console.WriteLine($"  Name: {firstName} {lastName}");
            Console.WriteLine("Press any key to continue...");
            Console.ReadKey();
        }
        catch (Exception ex)
        {
            Console.WriteLine($" Error creating staff member: {ex.Message}");
            Console.WriteLine("Press any key to continue...");
            Console.ReadKey();
        }
    }

    private void ViewAllStaff()
    {
        try
        {
            Console.Clear();
            Console.WriteLine("+--------------------------------------------+");
            Console.WriteLine("║     All Staff Members                      ║");
            Console.WriteLine("+--------------------------------------------+");
            Console.WriteLine();

            List<User> allUsers = _repository.GetAllUsers();

            if (allUsers.Count == 0)
            {
                Console.WriteLine("No staff members found.");
                Console.WriteLine("Press any key to continue...");
                Console.ReadKey();
                return;
            }

            // Display staff in table format
            Console.WriteLine($"{"ID",-6} {"Username",-18} {"Role",-18} {"Email",-28} {"Name",-24}");
            Console.WriteLine(new string('─', 100));

            foreach (User user in allUsers)
            {
                string fullName = $"{user.FirstName} {user.LastName}";
                Console.WriteLine($"{user.UserId,-6} {user.Username,-18} {user.Role,-18} {user.Email,-28} {fullName,-24}");
            }

            Console.WriteLine();
            Console.WriteLine("Press any key to continue...");
            Console.ReadKey();
        }
        catch (Exception ex)
        {
            Console.WriteLine($" Error retrieving staff: {ex.Message}");
            Console.WriteLine("Press any key to continue...");
            Console.ReadKey();
        }
    }

    private void DeleteStaffMember()
    {
        try
        {
            Console.Clear();
            Console.WriteLine("+--------------------------------------------+");
            Console.WriteLine("║     Delete Staff Member                    ║");
            Console.WriteLine("+--------------------------------------------+");
            Console.WriteLine();

            int userId = InputValidator.GetIntInput("Enter Staff ID to delete: ", 1, int.MaxValue);

            User userToDelete = _repository.GetUserById(userId);
            if (userToDelete == null)
            {
                Console.WriteLine(" Staff member not found.");
                Console.WriteLine("Press any key to continue...");
                Console.ReadKey();
                return;
            }

            // Display user info and ask for confirmation
            Console.WriteLine("\nStaff Member Details:");
            Console.WriteLine($"  ID: {userToDelete.UserId}");
            Console.WriteLine($"  Username: {userToDelete.Username}");
            Console.WriteLine($"  Role: {userToDelete.Role}");
            Console.WriteLine($"  Email: {userToDelete.Email}");
            Console.WriteLine($"  Name: {userToDelete.FirstName} {userToDelete.LastName}");
            Console.WriteLine();

            bool confirmed = InputValidator.GetConfirmation("Are you sure you want to delete this staff member? (y/n): ");

            if (confirmed)
            {
                _repository.DeleteUser(userId);
                Console.WriteLine("\n✓ Staff member deleted successfully!");
            }
            else
            {
                Console.WriteLine("\n Deletion cancelled.");
            }

            Console.WriteLine("Press any key to continue...");
            Console.ReadKey();
        }
        catch (Exception ex)
        {
            Console.WriteLine($" Error deleting staff member: {ex.Message}");
            Console.WriteLine("Press any key to continue...");
            Console.ReadKey();
        }
    }

    private void BookPassengers()
    {
        if (_repository == null)
        {
            Console.WriteLine(" Database connection error.");
            Console.ReadKey();
            return;
        }

        try
        {
            Console.Clear();
            Console.WriteLine("+--------------------------------------------+");
            Console.WriteLine("║     Book Passenger on Flight               ║");
            Console.WriteLine("+--------------------------------------------+");
            Console.WriteLine();

            // Get all passengers
            List<Passenger> passengers = _repository.GetAllPassengers();
            if (passengers.Count == 0)
            {
                Console.WriteLine(" No passengers found in the system.");
                Console.ReadKey();
                return;
            }

            Console.WriteLine("Available Passengers:");
            for (int i = 0; i < passengers.Count; i++)
            {
                User user = _repository.GetUserById(passengers[i].UserId);
                string name = user != null ? user.GetDisplayName() : "Unknown";
                Console.WriteLine($"{i + 1}. ID: {passengers[i].PassengerId} - {name} ({passengers[i].PassportNumber})");
            }

            Console.WriteLine();
            int passengerChoice = InputValidator.GetIntInput("Select passenger number: ", 1, passengers.Count);
            Passenger selectedPassenger = passengers[passengerChoice - 1];
            User passengerUser = _repository.GetUserById(selectedPassenger.UserId);

            Console.WriteLine($"\n✓ Selected Passenger: {(passengerUser != null ? passengerUser.GetDisplayName() : "Unknown")}");
            Console.WriteLine($"  Passport: {selectedPassenger.PassportNumber}");
            Console.WriteLine();

            // Get all flights
            List<Flight> flights = _repository.GetAllFlights();
            if (flights.Count == 0)
            {
                Console.WriteLine(" No flights available.");
                Console.ReadKey();
                return;
            }

            Console.WriteLine("Available Flights:");
            for (int i = 0; i < flights.Count; i++)
            {
                int occupancy = _repository.GetFlightOccupancy(flights[i].FlightId);
                Console.WriteLine($"{i + 1}. {flights[i].FlightNumber} - {flights[i].Origin} to {flights[i].Destination} ({flights[i].Status}) - {occupancy}/{flights[i].Capacity} seats");
            }

            Console.WriteLine();
            int flightChoice = InputValidator.GetIntInput("Select flight number: ", 1, flights.Count);
            Flight selectedFlight = flights[flightChoice - 1];

            // Check if flight is full
            if (_repository.IsFlightFull(selectedFlight.FlightId))
            {
                Console.WriteLine($" Flight {selectedFlight.FlightNumber} is full. Cannot book.");
                Console.ReadKey();
                return;
            }

            // Check if passenger already booked on this flight
            List<Booking> existingBookings = _repository.GetBookingsByPassengerId(selectedPassenger.PassengerId);
            if (existingBookings.Any(b => b.FlightId == selectedFlight.FlightId))
            {
                Console.WriteLine($" Passenger is already booked on flight {selectedFlight.FlightNumber}.");
                Console.ReadKey();
                return;
            }

            Console.WriteLine($"\n✓ Selected Flight: {selectedFlight.FlightNumber}");
            Console.WriteLine($"  Route: {selectedFlight.Origin} → {selectedFlight.Destination}");
            Console.WriteLine($"  Departure: {selectedFlight.DepartureTime:yyyy-MM-dd HH:mm}");
            Console.WriteLine($"  Status: {selectedFlight.Status}");
            Console.WriteLine();

            // Generate seat number
            List<Booking> flightBookings = _repository.GetBookingsByFlightId(selectedFlight.FlightId);
            string nextSeat = GenerateNextSeat(flightBookings, selectedFlight.Capacity);

            if (nextSeat == null)
            {
                Console.WriteLine(" Could not generate a seat number. Flight may be full.");
                Console.ReadKey();
                return;
            }

            Console.WriteLine($"✓ Next available seat: {nextSeat}");
            Console.WriteLine();

            if (InputValidator.GetConfirmation("Proceed with booking?"))
            {
                Booking newBooking = new Booking
                {
                    FlightId = selectedFlight.FlightId,
                    PassengerId = selectedPassenger.PassengerId,
                    SeatNumber = nextSeat,
                    BookingStatus = "Confirmed",
                    BookingDate = DateTime.Now,
                    CheckinTime = DateTime.MinValue,
                    BoardingTime = DateTime.MinValue
                };

                _repository.AddBooking(newBooking);

                // Log the booking creation in audit log
                AuditLog auditLog = new AuditLog
                {
                    UserId = UserId,
                    Action = "CREATE",
                    TableName = "Booking",
                    RecordId = newBooking.BookingId,
                    OldValues = "-",
                    NewValues = $"PassengerId={selectedPassenger.PassengerId}, FlightId={selectedFlight.FlightId}, Seat={nextSeat}, Status=Confirmed",
                    Timestamp = DateTime.Now
                };
                _repository.AddAuditLog(auditLog);

                Console.WriteLine("\n✓ Booking created successfully!");
                Console.WriteLine($"  Passenger: {(passengerUser != null ? passengerUser.GetDisplayName() : "Unknown")}");
                Console.WriteLine($"  Flight: {selectedFlight.FlightNumber}");
                Console.WriteLine($"  Seat: {nextSeat}");
                Console.WriteLine($"  Status: Confirmed");
            }

            Console.WriteLine();
            Console.WriteLine("Press any key to continue...");
            Console.ReadKey();
        }
        catch (Exception ex)
        {
            Console.WriteLine($" Error booking passenger: {ex.Message}");
            Console.WriteLine("Press any key to continue...");
            Console.ReadKey();
        }
    }

    private string GenerateNextSeat(List<Booking> bookings, int capacity)
    {
        // Get list of occupied seats
        HashSet<string> occupiedSeats = new HashSet<string>();
        foreach (var booking in bookings)
        {
            if (booking.BookingStatus != "Cancelled")
            {
                occupiedSeats.Add(booking.SeatNumber);
            }
        }

        // Generate seats: A1-A50, B1-B50, etc. based on capacity
        int seatsPerRow = 6; // 6 seats per row
        int rows = (capacity + seatsPerRow - 1) / seatsPerRow;

        for (int row = 0; row < rows; row++)
        {
            char rowLetter = (char)('A' + row);
            for (int seat = 1; seat <= seatsPerRow && (row * seatsPerRow + seat) <= capacity; seat++)
            {
                string seatNumber = $"{rowLetter}{seat}";
                if (!occupiedSeats.Contains(seatNumber))
                {
                    return seatNumber;
                }
            }
        }

        return null; // No available seats
    }

    private void ViewAuditLogs()
    {
        if (_repository == null)
        {
            Console.WriteLine(" Database connection error.");
            Console.ReadKey();
            return;
        }

        try
        {
            Console.Clear();
            Console.WriteLine("+--------------------------------------------+");
            Console.WriteLine("║     Audit Log Viewer                       ║");
            Console.WriteLine("+--------------------------------------------+");
            Console.WriteLine();

            List<AuditLog> allLogs = _repository.GetAllAuditLogs();

            if (allLogs.Count == 0)
            {
                Console.WriteLine("No audit logs found.");
                Console.WriteLine("Press any key to continue...");
                Console.ReadKey();
                return;
            }

            // Display audit logs in table format (last 20 entries)
            Console.WriteLine("Recent Audit Logs (Last 20 entries):");
            Console.WriteLine();

            // Table header
            Console.WriteLine($"{"Date/Time",-20} {"Action",-10} {"Table",-12} {"RecordId",-10} {"UserId",-8} {"Details",-50}");
            Console.WriteLine(new string('─', 120));

            int count = 0;
            foreach (var log in allLogs.Take(20))
            {
                string oldValues = log.OldValues?.Length > 15 ? log.OldValues.Substring(0, 15) + "..." : log.OldValues ?? "-";
                string newValues = log.NewValues?.Length > 15 ? log.NewValues.Substring(0, 15) + "..." : log.NewValues ?? "-";
                string details = $"Old:{oldValues} → New:{newValues}";

                Console.WriteLine($"{log.Timestamp:yyyy-MM-dd HH:mm:ss,-20} {log.Action,-10} {log.TableName,-12} {log.RecordId,-10} {log.UserId,-8} {details,-50}");
                count++;
            }

            Console.WriteLine();
            Console.WriteLine($"Showing {count} of {allLogs.Count} total audit entries");
            Console.WriteLine();

            // Option to view details of a specific log
            if (InputValidator.GetConfirmation("View detailed log entry?"))
            {
                int logId = InputValidator.GetIntInput("Enter Audit Log ID to view: ", 1, int.MaxValue);

                AuditLog detailedLog = allLogs.FirstOrDefault(l => l.AuditId == logId);
                if (detailedLog != null)
                {
                    Console.WriteLine();
                    Console.WriteLine("╔════════════════════════════════════════════╗");
                    Console.WriteLine("║        Detailed Audit Log Entry             ║");
                    Console.WriteLine("╚════════════════════════════════════════════╝");
                    Console.WriteLine();
                    Console.WriteLine($"Audit ID:     {detailedLog.AuditId}");
                    Console.WriteLine($"User ID:      {detailedLog.UserId}");
                    Console.WriteLine($"Action:       {detailedLog.Action}");
                    Console.WriteLine($"Table:        {detailedLog.TableName}");
                    Console.WriteLine($"Record ID:    {detailedLog.RecordId}");
                    Console.WriteLine($"Timestamp:    {detailedLog.Timestamp:yyyy-MM-dd HH:mm:ss}");
                    Console.WriteLine();
                    Console.WriteLine("Old Values (-):");
                    Console.WriteLine($"  {detailedLog.OldValues}");
                    Console.WriteLine();
                    Console.WriteLine("New Values (+):");
                    Console.WriteLine($"  {detailedLog.NewValues}");
                    Console.WriteLine();
                }
                else
                {
                    Console.WriteLine(" Audit log entry not found.");
                }
            }

            Console.WriteLine();
            Console.WriteLine("Press any key to continue...");
            Console.ReadKey();
        }
        catch (Exception ex)
        {
            Console.WriteLine($" Error loading audit logs: {ex.Message}");
            Console.WriteLine("Press any key to continue...");
            Console.ReadKey();
        }
    }
}