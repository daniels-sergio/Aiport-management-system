using System;

// Service class handling authentication logic
class AuthenticationService
{
    //Good coding practice to name private variables with C# with an underscore first
    private IDataRepository _repository;

    public AuthenticationService(IDataRepository repository)
    {
        _repository = repository;
    }

    //if authentication is successful returns User object
    public User Authenticate(string username, string password)
    {
        if (string.IsNullOrWhiteSpace(username) || string.IsNullOrWhiteSpace(password))
        {
            return null; //error handling for empty strings
        }

        return _repository.AuthenticateUser(username, password);
    }

   //login screen and authentication
    public User Login() // menu
    {
        while (true) 
        {
            try
            {
                Console.Clear();
                Console.WriteLine("=====================================================");
                Console.WriteLine("  SkyFlow > Welcome to SkyFlow Terminal Manager      ");
                Console.WriteLine("=====================================================");
                Console.WriteLine();
                Console.WriteLine("SkyFlow > Please enter your username:");
                
                string username = InputValidator.GetStringInput("Username: ");
                
                Console.Write("Password: ");
                string password = ReadPasswordMasked();
                    
                    //If password is empty
                if (string.IsNullOrWhiteSpace(password))
                {
                    Console.WriteLine();
                    Console.WriteLine(" Password cannot be empty. Try again.");
                    Console.Write("Press any key to continue...");
                    Console.ReadKey();
                    continue;
                }

                User user = Authenticate(username, password);

                if (user != null)
                {
                    Console.WriteLine();
                    Console.WriteLine($" Authentication successful. Role: {user.Role}");
                    System.Threading.Thread.Sleep(1000); //simulates delays in the system for 1 second
                    return user;
                }
                else
                {
                    Console.WriteLine();
                    Console.WriteLine(" Invalid username or password. Try again.");
                    Console.Write("Press any key to continue...");
                    Console.ReadKey();
                }
            }
            catch (Exception ex)
            {
                Console.WriteLine();
                Console.WriteLine($"Login error: {ex.Message}");
                Console.Write("Press any key to continue...");
                Console.ReadKey();
            }
        }
    }

   
    /// Reads password input with masked asterisks
    // As the user types in their password it is immediately displayed as asterisks for privacy
    private string ReadPasswordMasked()
    {
        string password = "";
        ConsoleKeyInfo key; // built in struct to represent a key being pressed

        do // do while loop because logic has to be implemented before the condition is true - because when no character has been entered
        // meaning that key doesn't necessary equal anything if its empty, the first character still has to show an asterisk
        {
            key = Console.ReadKey(true);
            if (key.Key != ConsoleKey.Backspace && key.Key != ConsoleKey.Enter) // ensures its only letters,numbers and symbols being typed
            {
                password += key.KeyChar;
                Console.Write("*");
            }
            else if (key.Key == ConsoleKey.Backspace && password.Length > 0)// backspace is only a valid charter if the user has actually typed something
            {
                password = password.Substring(0, password.Length - 1); //substring to cut back one space in the password and saves the new string string
                Console.Write("\b \b");  // removes the asterisk on the console
            }
        } while (key.Key != ConsoleKey.Enter);

        Console.WriteLine();
        return password;
    }
}
