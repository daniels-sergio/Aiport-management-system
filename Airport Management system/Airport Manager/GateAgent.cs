using System;
using System.Collections.Generic;
using System.Linq;

// GateAgent class with inheritance from User
class GateAgent : User
{
    private IDataRepository _repository;

    public GateAgent(int userId, string username, string passwordHash, string email, string firstName, string lastName, IDataRepository repository = null)
        : base(userId, username, passwordHash, "Gate Agent", email, firstName, lastName)
    {
        _repository = repository;
    }

    // polymorphism showing the implementation for gate agent - same methods, different outputs
    public override void DisplayDashboard()
    {
        bool running = true;
        while (running)
        {
            try
            {
                Console.Clear();
                Console.WriteLine($"+--------------------------------------------+");
                Console.WriteLine($"|     Gate Agent Dashboard                   |");
                Console.WriteLine($"|    Welcome, {GetDisplayName().PadRight(25)}|");
                Console.WriteLine($"+--------------------------------------------╝");
                Console.WriteLine();
                Console.WriteLine("1. View Flight Manifest");
                Console.WriteLine("2. Check-in Passenger");
                Console.WriteLine("3. Update Flight Status");
                Console.WriteLine("4. Logout");
                Console.WriteLine();

                string choice = InputValidator.GetMenuChoice(4);
                switch (choice)
                {
                    case "1":
                        ViewFlightManifest();
                        break;
                    case "2":
                        CheckinPassenger();
                        break;
                    case "3":
                        UpdateFlightStatus();
                        break;
                    case "4":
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

    private void ViewFlightManifest()
    {
        if (_repository == null)//if there is no data stored there cant be a connection to the database
        {
            Console.WriteLine(" Database connection error.");
            Console.ReadKey();
            return;
        }

        try
        {
            Console.Clear();
            Console.WriteLine("+--------------------------------------------+");
            Console.WriteLine("|     Flight Manifest                        |");
            Console.WriteLine("+--------------------------------------------╝");
            Console.WriteLine();

            List<Flight> flights = _repository.GetAllFlights();
            if (flights.Count == 0)
            {
                Console.WriteLine("No flights available.");
                Console.ReadKey();
                return;
            }

            Console.WriteLine("Available Flights:");
            for (int i = 0; i < flights.Count; i++)
            {
                Console.WriteLine($"{i + 1}. {flights[i].FlightNumber} - {flights[i].Origin} to {flights[i].Destination} ({flights[i].Status})");
            }

            Console.WriteLine();
            int flightChoice = InputValidator.GetIntInput("Select flight number: ", 1, flights.Count);

            Flight selectedFlight = flights[flightChoice - 1];
            List<Booking> bookings = _repository.GetBookingsByFlightId(selectedFlight.FlightId);

            Console.Clear();
            TableEngine.DisplayPassengerManifestTable(bookings, _repository);
            Console.WriteLine("\nPress any key to continue...");
            Console.ReadKey();
        }
        catch (Exception ex)
        {
            Console.WriteLine($" Error loading flight manifest: {ex.Message}");
            Console.WriteLine("Press any key to continue...");
            Console.ReadKey();
        }
    }

    private void CheckinPassenger()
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
            Console.WriteLine("|     Check-in Passenger                     |");
            Console.WriteLine("+--------------------------------------------+");
            Console.WriteLine();

            // Get passenger
            string searchInput = InputValidator.GetStringInput("Enter passenger ID: ");

            if (!int.TryParse(searchInput, out int passengerId))
            {
                Console.WriteLine(" Invalid passenger ID.");
                Console.ReadKey();
                return;
            }

            Passenger passenger = _repository.GetPassengerById(passengerId);
            if (passenger == null)
            {
                Console.WriteLine(" Passenger not found. Please try again.");
                Console.ReadKey();
                return;
            }

            User passengerUser = _repository.GetUserById(passenger.UserId);
            Console.WriteLine($" Passenger found - Passport Number: {passenger.PassportNumber} ");
            Console.WriteLine();

            // Get flight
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
                Console.WriteLine($"{i + 1}. {flights[i].FlightNumber} - {flights[i].Origin} to {flights[i].Destination} ({flights[i].Status})");
            }

            Console.WriteLine();
            int flightChoice = InputValidator.GetIntInput("Select flight number: ", 1, flights.Count);
            Flight selectedFlight = flights[flightChoice - 1];

            // Check flight status
            if (selectedFlight.Status != "Scheduled" && selectedFlight.Status != "Boarding")
            {
                Console.WriteLine($" Flight {selectedFlight.FlightNumber} is not available for check-in (Status: {selectedFlight.Status}).");
                Console.ReadKey();
                return;
            }

            // Get booking for this passenger on this flight
            List<Booking> bookings = _repository.GetBookingsByPassengerId(passenger.PassengerId);
            Booking booking = bookings.FirstOrDefault(b => b.FlightId == selectedFlight.FlightId);

            if (booking == null)
            {
                Console.WriteLine(" Passenger is not booked on this flight.");
                Console.ReadKey();
                return;
            }

            Console.WriteLine();
            Console.WriteLine($" Booking found:");
            Console.WriteLine($"  Seat: {booking.SeatNumber}");
            Console.WriteLine($"  Status: {booking.BookingStatus}");
            Console.WriteLine();

            if (booking.BookingStatus == "Checked-in")
            {
                Console.WriteLine(" Passenger already checked in.");
                Console.ReadKey();
                return;
            }

            if (booking.BookingStatus == "Boarded")
            {
                Console.WriteLine(" Passenger already boarded.");
                Console.ReadKey();
                return;
            }

            if (InputValidator.GetConfirmation("Check in passenger?"))
            {
                booking.BookingStatus = "Checked-in";
                booking.CheckinTime = DateTime.Now;
                _repository.UpdateBooking(booking);

                // Prompt for baggage information
                int baggageCount = InputValidator.GetIntInput("Enter number of baggage items: ", 0, 10);

                string baggageDetails = $"Baggage count: {baggageCount}, Items: ";

                for (int i = 1; i <= baggageCount; i++)
                {
                    Console.WriteLine($"\nBaggage Item #{i}:");
                    string baggageTag = InputValidator.GetStringInput("  Enter baggage tag: ", 50);
                    decimal weight = InputValidator.GetDecimalInput("  Enter weight (kg): ", 0, 50);

                    Baggage baggage = new Baggage
                    {
                        BookingId = booking.BookingId,
                        Weight = weight,
                        BaggageTag = baggageTag,
                        Status = "Checked"
                    };

                    _repository.AddBaggage(baggage);
                    baggageDetails += $"({baggageTag}:{weight}kg)";

                    if (i < baggageCount)
                        baggageDetails += ", ";
                }

                // Log the check-in event in audit log
                AuditLog checkinLog = new AuditLog
                {
                    UserId = UserId,
                    Action = "CHECKIN",
                    TableName = "Booking",
                    RecordId = booking.BookingId,
                    OldValues = $"Status=Confirmed, CheckinTime=(empty)",
                    NewValues = $"Status=Checked-in, CheckinTime={booking.CheckinTime:yyyy-MM-dd HH:mm:ss}, {baggageDetails}",
                    Timestamp = DateTime.Now
                };
                _repository.AddAuditLog(checkinLog);

                // Log each baggage item
                if (baggageCount > 0)
                {
                    List<Baggage> addedBaggage = _repository.GetBaggageByBookingId(booking.BookingId);
                    foreach (var bag in addedBaggage.TakeLast(baggageCount))
                    {
                        AuditLog baggageLog = new AuditLog
                        {
                            UserId = UserId,
                            Action = "CREATE",
                            TableName = "Baggage",
                            RecordId = bag.BaggageId,
                            OldValues = "-",
                            NewValues = $"BookingId={booking.BookingId}, Tag={bag.BaggageTag}, Weight={bag.Weight}kg, Status=Checked",
                            Timestamp = DateTime.Now
                        };
                        _repository.AddAuditLog(baggageLog);
                    }
                }

                Console.WriteLine($" Passenger {passenger.PassportNumber} checked in successfully.");
                if (baggageCount > 0)
                    Console.WriteLine($" {baggageCount} baggage item(s) processed.");
            }

            Console.ReadKey();
        }
        catch (Exception ex)
        {
            Console.WriteLine($" Error checking in passenger: {ex.Message}");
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
            Console.WriteLine("|     Update Flight Status                   |");
            Console.WriteLine("+--------------------------------------------╝");
            Console.WriteLine();

            List<Flight> flights = _repository.GetAllFlights();
            if (flights.Count == 0)
            {
                Console.WriteLine("No flights available.");
                Console.ReadKey();
                return;
            }

            Console.WriteLine("Available Flights:");
            for (int i = 0; i < flights.Count; i++)
            {
                Console.WriteLine($"{i + 1}. {flights[i].FlightNumber} - {flights[i].Origin} to {flights[i].Destination} ({flights[i].Status})");
            }

            Console.WriteLine();
            int flightChoice = InputValidator.GetIntInput("Select flight number: ", 1, flights.Count);

            Flight selectedFlight = flights[flightChoice - 1];
            Console.WriteLine($"\nCurrent Flight: {selectedFlight.FlightNumber}");
            Console.WriteLine($"Current Status: {selectedFlight.Status}");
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
                _ => selectedFlight.Status
            };

            // Validation: Cannot board a flight if it's full
            if (newStatus == "Boarding")
            {
                if (_repository.IsFlightFull(selectedFlight.FlightId))
                {
                    Console.WriteLine(" Cannot board - flight is at full capacity.");
                    Console.ReadKey();
                    return;
                }
            }

            // Validation: Cannot depart if not all passengers have boarded
            if (newStatus == "Departed")
            {
                List<Booking> pendingBookings = _repository.GetBookingsByFlightId(selectedFlight.FlightId)
                    .FindAll(b => b.BookingStatus != "Boarded" && b.BookingStatus != "Cancelled");

                if (pendingBookings.Count > 0)
                {
                    Console.WriteLine($" Cannot depart - {pendingBookings.Count} passenger(s) not boarded yet.");
                    Console.ReadKey();
                    return;
                }
            }

            string oldStatus = selectedFlight.Status;
            selectedFlight.Status = newStatus;
            _repository.UpdateFlight(selectedFlight);

            // Log the flight status update in audit log
            AuditLog auditLog = new AuditLog
            {
                UserId = UserId,
                Action = "UPDATE",
                TableName = "Flight",
                RecordId = selectedFlight.FlightId,
                OldValues = $"Status={oldStatus}",
                NewValues = $"Status={newStatus}",
                Timestamp = DateTime.Now
            };
            _repository.AddAuditLog(auditLog);

            Console.WriteLine(" Flight status updated successfully!");
            Console.ReadKey();
        }
        catch (Exception ex)
        {
            Console.WriteLine($" Error updating flight status: {ex.Message}");
            Console.WriteLine("Press any key to continue...");
            Console.ReadKey();
        }
    }
}
