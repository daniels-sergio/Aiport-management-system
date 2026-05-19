using System;

//Helper class for input validation and safe parsing across all different operations, instead of constantly doing manual validation
static class InputValidator
{
    //
    //Safely parse an integer with validation
    //
    public static bool TryParseInt(string input, out int result)
    {
        return int.TryParse(input, out result);
    }

    //
    //Safely parse a decimal with validation
    //
    public static bool TryParseDecimal(string input, out decimal result)
    {
        return decimal.TryParse(input, out result);
    }

    //
    //Safely parse a DateTime with validation
    //
    public static bool TryParseDateTime(string input, out DateTime result)
    {
        return DateTime.TryParse(input, out result);
    }

    //
    //Validates that string is not null or whitespace
    //
    public static bool ValidateNonEmpty(string input, out string error)
    {
        if (string.IsNullOrWhiteSpace(input))
        {
            error = "Input cannot be empty. Please try again.";
            return false;
        }
        error = null;
        return true;
    }

    //
    //Validates email format
    //
    public static bool ValidateEmail(string email, out string error)
    {
        try
        {
            var addr = new System.Net.Mail.MailAddress(email);
            error = null;
            return addr.Address == email;
        }
        catch
        {
            error = "Invalid email format. Please try again.";
            return false;
        }
    }

    //
    //Validates a number is within range
    //
    public static bool ValidateRange(int value, int min, int max, out string error)
    {
        if (value < min || value > max)
        {
            error = $"Please enter a number between {min} and {max}.";
            return false;
        }
        error = null;
        return true;
    }

    //
    //Gets safe integer input from user with validation and retry logic
    //
    public static int GetIntInput(string prompt, int min = int.MinValue, int max = int.MaxValue)
    {
        while (true)
        {
            Console.Write(prompt);
            string input = Console.ReadLine();

            if (!TryParseInt(input, out int result))
            {
                Console.WriteLine("✗ Invalid input. Please enter a valid number.");
                continue;
            }

            if (!ValidateRange(result, min, max, out string error))
            {
                Console.WriteLine($"✗ {error}");
                continue;
            }

            return result;
        }
    }

    //
    //Gets safe decimal input from user with validation and retry logic
    //
    public static decimal GetDecimalInput(string prompt, decimal min = decimal.MinValue, decimal max = decimal.MaxValue)
    {
        while (true)
        {
            Console.Write(prompt);
            string input = Console.ReadLine();

            if (!TryParseDecimal(input, out decimal result))
            {
                Console.WriteLine("✗ Invalid input. Please enter a valid decimal number.");
                continue;
            }

            if (result < min || result > max)
            {
                Console.WriteLine($"✗ Please enter a number between {min} and {max}.");
                continue;
            }

            return result;
        }
    }

    //
    //Gets safe DateTime input from user with validation and retry logic
    //
    public static DateTime GetDateTimeInput(string prompt)
    {
        while (true)
        {
            Console.Write(prompt);
            string input = Console.ReadLine();

            if (!TryParseDateTime(input, out DateTime result))
            {
                Console.WriteLine("✗ Invalid date/time format. Please use format: yyyy-MM-dd HH:mm");
                continue;
            }

            //Validate that date is not in the past
            if (result < DateTime.Now)
            {
                Console.WriteLine("✗ Please enter a future date/time.");
                continue;
            }

            return result;
        }
    }

    //
    //Gets safe string input from user with non-empty validation
    //
    public static string GetStringInput(string prompt, int maxLength = 100)
    {
        while (true)
        {
            Console.Write(prompt);
            string input = Console.ReadLine();

            if (!ValidateNonEmpty(input, out string error))
            {
                Console.WriteLine($"✗ {error}");
                continue;
            }

            if (input.Length > maxLength)
            {
                Console.WriteLine($"✗ Input exceeds maximum length of {maxLength} characters.");
                continue;
            }

            return input;
        }
    }

    //
    //Gets yes/no confirmation from user
    //
    public static bool GetConfirmation(string prompt)
    {
        while (true)
        {
            Console.Write(prompt + " (Y/N): ");
            string input = Console.ReadLine()?.ToUpper();

            if (input == "Y") return true;
            if (input == "N") return false;

            Console.WriteLine("✗ Please enter Y or N.");
        }
    }

    //
    //Gets safe email input from user with validation and retry logic
    //
    public static string GetEmailInput(string prompt)
    {
        while (true)
        {
            Console.Write(prompt);
            string input = Console.ReadLine();

            if (!ValidateNonEmpty(input, out string emptyError))
            {
                Console.WriteLine($"✗ {emptyError}");
                continue;
            }

            if (!ValidateEmail(input, out string emailError))
            {
                Console.WriteLine($"✗ {emailError}");
                continue;
            }

            return input;
        }
    }

    //
    //Gets menu choice from user with validation
    //
    public static string GetMenuChoice(int maxOption)
    {
        while (true)
        {
            Console.Write("Select an option: ");
            string choice = Console.ReadLine();

            if (!TryParseInt(choice, out int option))
            {
                Console.WriteLine($" Invalid option. Please enter a number between 1 and {maxOption}.");
                continue;
            }

            if (!ValidateRange(option, 1, maxOption, out string error))
            {
                Console.WriteLine($" {error}");
                continue;
            }

            return choice;
        }
    }
}
