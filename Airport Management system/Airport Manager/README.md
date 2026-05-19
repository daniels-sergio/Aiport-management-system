# SkyFlow Terminal Manager - Console Application

## Project Overview
SkyFlow is a comprehensive Console-Based Airport & Airline Management System built in C# using .NET 10.0. It demonstrates advanced Object-Oriented Programming (OOP) principles including Inheritance, Encapsulation, Polymorphism, and Abstraction, combined with persistent SQL Server database integration.



## Entity Relationships

### Core Entities
- **User**: Base entity (Users can be Admins or Gate Agents)
  - One-to-Many: User → Passenger
  - One-to-Many: User → Crew
  - One-to-Many: User → Notification
  - One-to-Many: User → AuditLog
  
- **Flight**: Manages flight schedules
  - Many-to-One: Flight → Airport (Origin/Destination)
  - One-to-Many: Flight → Booking
  - One-to-Many: Flight → FlightLog
  - One-to-One: Flight → FlightAssignment

- **Passenger**: Extends User with passenger-specific info
  - Many-to-One: Passenger → User
  - One-to-Many: Passenger → Booking

- **Booking**: Links passengers to flights
  - Many-to-One: Booking → Flight
  - Many-to-One: Booking → Passenger
  - One-to-Many: Booking → Baggage

- **Crew**: Flight crew members
  - Many-to-One: Crew → User
  - One-to-Many: Crew → FlightAssignment (as Pilot/CoPilot)

- **FlightAssignment**: Links flights to aircraft and crew
  - Many-to-One: FlightAssignment → Flight
  - Many-to-One: FlightAssignment → Aircraft
  - Many-to-One: FlightAssignment → Crew (Pilot & CoPilot)

- **Aircraft**: Aircraft information
  - One-to-Many: Aircraft → FlightAssignment

- **Airport**: Airport details
- **Baggage**: Passenger baggage tracking
- **Notification**: User notifications
- **AuditLog**: System audit trail
- **FlightLog**: Flight activity logging

## OOP Architecture

### 1. Inheritance
```
User (Abstract Base Class)
├── Admin
└── GateAgent
```
The base `User` class contains common properties and abstract methods. `Admin` and `GateAgent` inherit from `User` and implement their own specific behavior.

### 2. Encapsulation
- Private fields with public properties (e.g., `PasswordHash`, `Username`)
- Business logic encapsulated in methods (e.g., `VerifyPassword()`, `UpdateFlightStatus()`)
- Private dashboard methods preventing direct access to sensitive operations

### 3. Polymorphism
- **Method Overriding**: Both `Admin` and `GateAgent` override `DisplayDashboard()` to show role-specific menus
- **Virtual Methods**: `GetDisplayName()` can be overridden by subclasses
- **Abstract Methods**: `DisplayDashboard()` forces derived classes to implement their own version

### 4. Abstraction
- **IDataRepository Interface**: Separates business logic from database logic
  - Defines methods for CRUD operations without implementation details
  - Allows for swapping different implementations (SqlDataRepository, MockRepository, etc.)
- **TableEngine**: Abstracts table rendering complexity
- **AuthenticationService**: Abstracts authentication logic

## Database Setup

### SQL Server Database Creation
```sql
CREATE DATABASE FlightDB;
```

### Required Tables (T-SQL)

```sql
USE FlightDB;

-- Users Table
CREATE TABLE [User] (
    UserId INT IDENTITY(1,1) PRIMARY KEY,
    Username NVARCHAR(50) UNIQUE NOT NULL,
    PasswordHash NVARCHAR(255) NOT NULL,
    Role NVARCHAR(20) NOT NULL,
    Email NVARCHAR(100) NOT NULL,
    FirstName NVARCHAR(50) NOT NULL,
    LastName NVARCHAR(50) NOT NULL,
    CreatedAt DATETIME DEFAULT GETDATE()
);

-- Flights Table
CREATE TABLE Flight (
    FlightId INT IDENTITY(1,1) PRIMARY KEY,
    FlightNumber NVARCHAR(10) UNIQUE NOT NULL,
    Origin NVARCHAR(50) NOT NULL,
    Destination NVARCHAR(50) NOT NULL,
    DepartureTime DATETIME NOT NULL,
    ArrivalTime DATETIME NOT NULL,
    Capacity INT NOT NULL,
    Status NVARCHAR(20) NOT NULL,
    CurrentOccupancy INT DEFAULT 0,
    GateAgentId INT,
    FOREIGN KEY (GateAgentId) REFERENCES [User](UserId)
);

-- Passengers Table
CREATE TABLE Passenger (
    PassengerId INT IDENTITY(1,1) PRIMARY KEY,
    UserId INT NOT NULL,
    PassportNumber NVARCHAR(20) UNIQUE NOT NULL,
    DateOfBirth DATE NOT NULL,
    Nationality NVARCHAR(50) NOT NULL,
    ContactNumber NVARCHAR(20) NOT NULL,
    FOREIGN KEY (UserId) REFERENCES [User](UserId)
);

-- Bookings Table
CREATE TABLE Booking (
    BookingId INT IDENTITY(1,1) PRIMARY KEY,
    FlightId INT NOT NULL,
    PassengerId INT NOT NULL,
    SeatNumber NVARCHAR(10) NOT NULL,
    BookingStatus NVARCHAR(20) NOT NULL,
    BookingDate DATETIME DEFAULT GETDATE(),
    CheckinTime DATETIME,
    BoardingTime DATETIME,
    FOREIGN KEY (FlightId) REFERENCES Flight(FlightId),
    FOREIGN KEY (PassengerId) REFERENCES Passenger(PassengerId)
);

-- Aircraft Table
CREATE TABLE Aircraft (
    AircraftId INT IDENTITY(1,1) PRIMARY KEY,
    AircraftType NVARCHAR(50) NOT NULL,
    RegistrationNumber NVARCHAR(20) UNIQUE NOT NULL,
    Manufacturer NVARCHAR(50) NOT NULL,
    Capacity INT NOT NULL,
    Status NVARCHAR(20) NOT NULL
);

-- Crew Table
CREATE TABLE Crew (
    CrewId INT IDENTITY(1,1) PRIMARY KEY,
    UserId INT NOT NULL,
    CrewType NVARCHAR(20) NOT NULL,
    LicenseNumber NVARCHAR(50) NOT NULL,
    YearsOfExperience INT NOT NULL,
    Status NVARCHAR(20) NOT NULL,
    FOREIGN KEY (UserId) REFERENCES [User](UserId)
);

-- FlightAssignment Table
CREATE TABLE FlightAssignment (
    AssignmentId INT IDENTITY(1,1) PRIMARY KEY,
    FlightId INT NOT NULL,
    AircraftId INT NOT NULL,
    PilotId INT NOT NULL,
    CoFlotId INT NOT NULL,
    AssignedDate DATETIME DEFAULT GETDATE(),
    FOREIGN KEY (FlightId) REFERENCES Flight(FlightId),
    FOREIGN KEY (AircraftId) REFERENCES Aircraft(AircraftId),
    FOREIGN KEY (PilotId) REFERENCES Crew(CrewId),
    FOREIGN KEY (CoFlotId) REFERENCES Crew(CrewId)
);

-- Baggage Table
CREATE TABLE Baggage (
    BaggageId INT IDENTITY(1,1) PRIMARY KEY,
    BookingId INT NOT NULL,
    Weight DECIMAL(5,2) NOT NULL,
    BaggageTag NVARCHAR(20) NOT NULL,
    Status NVARCHAR(20) NOT NULL,
    FOREIGN KEY (BookingId) REFERENCES Booking(BookingId)
);

-- FlightLog Table
CREATE TABLE FlightLog (
    LogId INT IDENTITY(1,1) PRIMARY KEY,
    FlightId INT NOT NULL,
    Action NVARCHAR(100) NOT NULL,
    PerformedBy INT NOT NULL,
    PerformedAt DATETIME DEFAULT GETDATE(),
    Details NVARCHAR(500),
    FOREIGN KEY (FlightId) REFERENCES Flight(FlightId),
    FOREIGN KEY (PerformedBy) REFERENCES [User](UserId)
);

-- Notification Table
CREATE TABLE Notification (
    NotificationId INT IDENTITY(1,1) PRIMARY KEY,
    UserId INT NOT NULL,
    Message NVARCHAR(500) NOT NULL,
    Type NVARCHAR(20) NOT NULL,
    IsRead BIT DEFAULT 0,
    CreatedAt DATETIME DEFAULT GETDATE(),
    FOREIGN KEY (UserId) REFERENCES [User](UserId)
);

-- AuditLog Table
CREATE TABLE AuditLog (
    AuditId INT IDENTITY(1,1) PRIMARY KEY,
    UserId INT NOT NULL,
    Action NVARCHAR(100) NOT NULL,
    TableName NVARCHAR(50) NOT NULL,
    RecordId INT NOT NULL,
    OldValues NVARCHAR(MAX),
    NewValues NVARCHAR(MAX),
    Timestamp DATETIME DEFAULT GETDATE(),
    FOREIGN KEY (UserId) REFERENCES [User](UserId)
);

-- Airport Table
CREATE TABLE Airport (
    AirportId INT IDENTITY(1,1) PRIMARY KEY,
    AirportCode NVARCHAR(10) UNIQUE NOT NULL,
    AirportName NVARCHAR(100) NOT NULL,
    City NVARCHAR(50) NOT NULL,
    Country NVARCHAR(50) NOT NULL
);

-- Sample Data Insertion
-- Before I implemented the hashing passwords I inserted a base user to test with hence the password is plain
-- After that, I implemented hashing and every new value added by the admin dashboard will be hashed and stored securely

-- As it stands there will be one 

  
  -- to avoid issues without being to log in please enter the statement below to enter a record thats already hasehd

  INSERT INTO [User] (Username, PasswordHash, Role, Email, FirstName, LastName)
  VALUES ('admin','migration2026$XxPA6X8v0sJfi7/PxCC7+di+JkP8tMjnjeiJ2sxRWi8=',	'Administrator',	'admin@skyflow.com',	'Admin','User','2026-04-07 11:35:15.050')

  ## PLEASE note - the reason why the salt is different is because I didnt add the feature till later so that salt was for migrating versions


 
  -- and use the user name and password from  the first statement

  -- Once logged in, create a gate agent user to make use of their feature
-- Based on the schema in the assignment, before adding passengers we need to put them into the users

INSERT INTO [User] (Username, PasswordHash, Role, Email, FirstName, LastName, CreatedAt)
VALUES
('user1', 'hash1', 'Passenger', 'user1@mail.com', 'Thabo', 'Mokoena', GETDATE()),
('user2', 'hash2', 'Passenger', 'user2@mail.com', 'Naledi', 'Khumalo', GETDATE()),
('user3', 'hash3', 'Passenger', 'user3@mail.com', 'Sipho', 'Dlamini', GETDATE()),
('user4', 'hash4', 'Passenger', 'user4@mail.com', 'Ayesha', 'Patel', GETDATE()),
('user5', 'hash5', 'Passenger', 'user5@mail.com', 'John', 'Smith', GETDATE()),
('user6', 'hash6', 'Passenger', 'user6@mail.com', 'Lerato', 'Nkosi', GETDATE()),
('user7', 'hash7', 'Passenger', 'user7@mail.com', 'Michael', 'Brown', GETDATE()),
('user8', 'hash8', 'Passenger', 'user8@mail.com', 'Zanele', 'Zulu', GETDATE()),
('user9', 'hash9', 'Passenger', 'user9@mail.com', 'David', 'Johnson', GETDATE()),
('user10', 'hash10', 'Passenger', 'user10@mail.com', 'Nomsa', 'Mabaso', GETDATE());


INSERT INTO Passenger (UserId, PassportNumber, DateOfBirth, Nationality, ContactNumber)
VALUES
(3, '1234567890', '1995-03-12', 'South African', '0823456789'),
(4, '2345678901', '1990-07-25', 'South African', '0834567890'),
(5, '3456789012', '1998-11-05', 'South African', '0845678901'),
(6, '4567890123', '1992-01-18', 'South African', '0812345678'),
(7, '5678901234', '1989-06-30', 'South African', '0821112233'),
(8 '6789012345', '1993-09-14', 'South African', '0832223344'),
(9, '7890123456', '1991-12-02', 'South African', '0843334455'),
(10, '8901234567', '1999-04-21', 'South African', '0814445566'),
(11, '9012345678', '1997-08-09', 'South African', '0825556677'),
(12, '1122334455', '1994-10-10', 'South African', '0836667788');
 

INSERT INTO Flight (FlightNumber, Origin, Destination, DepartureTime, ArrivalTime, Capacity, Status, GateAgentId)
VALUES 
    ('SF102', 'CPT', 'JHB', '2026-04-07 08:30:00', '2026-04-07 10:15:00', 180, 'Scheduled', 2),
    ('SF221', 'DBN', 'CPM', '2026-04-07 10:15:00', '2026-04-07 12:00:00', 160, 'Scheduled', 2),
    ('SF305', 'JHB', 'PLZ', '2026-04-07 13:45:00', '2026-04-07 15:30:00', 150, 'Scheduled', 2);
```




## Running the Application

### Prerequisites
- .NET 10.0 or later
- SQL Server (Express, Standard, or Enterprise)
- Microsoft.Data.SqlClient NuGet package

### Installation Steps
1. Clone/create the project
2. Restore NuGet packages:
   ```bash
   dotnet restore
   ```
3. Update the connection string in `Program.cs` if needed
4. Create the database using the SQL script above
5. Run the application:
   ```bash
   dotnet run
   ```

## User Workflows

### Admin Workflow
1. **Login**: Enter credentials (default: admin/admin123)
2. **Dashboard Options**:
   - **Manage Flights**: Create new flights, view all flights, update flight status
   - **View System Overview**: See total flights, passengers, and status distribution
   - **Manage Staff**: Add new staff members (expandable feature)
   - **Logout**: Exit and return to login screen

### Gate Agent Workflow
1. **Login**: Enter credentials (default: gateagent1/gate123)
2. **Dashboard Options**:
   - **View Flight Manifest**: Select a flight and see passenger list with seats and check-in status
   - **Check-in Passenger**: Search by passenger ID or passport number and update status to "Boarded"
   - **Update Flight Status**: Change flight status (with business logic validation)
   - **Logout**: Exit and return to login screen

### Business Logic Validations
-  Cannot board a passenger if flight is at full capacity
-  Cannot depart a flight if passengers haven't boarded
-  Cannot check-in a passenger on a flight that has already departed
-  Status transitions are controlled through methods, not direct assignment (Encapsulation)

## Data Persistence
- All changes are immediately persisted to a local SQL Server
- When the application restarts, all flights, passengers, and booking statuses remain intact
- No data is lost when the app closes

## Console Display Features
- **ASCII Table Engine**: All data displays in aligned, bordered tables with Unicode box-drawing characters
- **Clear Headers**: Column names are easy to read and identify
- **Formatted Columns**: Dates, states, numbers are displayed appropriately
- **User-Friendly**: Masks password input during login

## File Structures

### Core Classes
- `User.cs`: Base abstract User class
- `Admin.cs`: Admin user role
- `GateAgent.cs`: Gate Agent user role

### Data Models
- `Flight.cs`, `Passenger.cs`, `Booking.cs`, `Aircraft.cs`, `Crew.cs`, `Baggage.cs`, etc.

### Services & Utilities
- `IDataRepository.cs`: Interface defining data access contract
- `SqlDataRepository.cs`: SQL Server implementation
- `AuthenticationService.cs`: Handles user authentication
- `TableEngine.cs`: Console table rendering

### Main Entry
- `Program.cs`: Application entry point with main loop

## Grading Rubric Coverage

| Criteria | Implementation |
|----------|-----------------|
| **OOP Architecture (30 pts)** |  Inheritance (User hierarchy), Abstraction (IDataRepository), Encapsulation (private fields), Polymorphism (DisplayDashboard override) |
| **SQL Persistence (25 pts)** |  ADO.NET with SqlConnection/SqlCommand, CRUD operations, data persists across restarts |
| **The "Table" Engine (15 pts)** |  TableEngine class renders flights and passengers in aligned grid format |
| **Business Logic (15 pts)** |  Flight capacity validation, boarding logic, status checks |
| **Input Validation (10 pts)** |  Handles nulls, invalid IDs, invalid status transitions gracefully |
| **Documentation (5 pts)** |  This README and inline code comments |



**Version**: 1.0  
**Created**: April 2026
