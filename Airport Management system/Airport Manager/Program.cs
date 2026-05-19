using System;
using Microsoft.Data.SqlClient;

class Program
{
    static void Main()
    {
        // Database connection string - Update with your actual SQL Server connection
        // Added TrustServerCertificate=true to handle SSL certificate issues
        string connectionString = "Server=.;Database=FlightDB;Trusted_Connection=True;TrustServerCertificate=true;Encrypt=false;";

        try
        {
            // Initialize repository and services
            IDataRepository repository = new SqlDataRepository(connectionString);
            AuthenticationService authService = new AuthenticationService(repository);

            Console.OutputEncoding = System.Text.Encoding.UTF8;

            // Main application loop
            bool appRunning = true;
            while (appRunning)
            {
                try
                {
                    // Authenticate user
                    User loggedInUser = authService.Login();

                    if (loggedInUser != null)
                    {
                        // Display role-specific dashboard (Polymorphism in action)
                        loggedInUser.DisplayDashboard();
                    }

                    // Ask if user wants to login again
                    Console.Clear();
                    Console.WriteLine("SkyFlow > Thank you for using SkyFlow.");
                    
                    if (InputValidator.GetConfirmation("Login again?"))
                    {
                        continue;
                    }
                    else
                    {
                        appRunning = false;
                    }
                }
                catch (Exception ex)
                {
                    Console.WriteLine($" An error occurred: {ex.Message}");
                    Console.WriteLine("Press any key to continue...");
                    Console.ReadKey();
                }
            }

            Console.WriteLine("Goodbye!");
        }
        catch (SqlException ex)
        {
            Console.WriteLine($"Database connection error: {ex.Message}");
            Console.WriteLine("Ensure your SQL Server is running and the connection string is correct.");
            Console.ReadKey();
        }
        catch (Exception ex)
        {
            Console.WriteLine($"An error occurred: {ex.Message}");
            Console.ReadKey();
        }
    }
}
