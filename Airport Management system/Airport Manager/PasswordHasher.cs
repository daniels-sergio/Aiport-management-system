using System;
using System.Security.Cryptography;
using System.Text;

// Helper class for password hashing and verification using SHA-256
static class PasswordHasher
{

    // Salt for hashing
    private static readonly string SALT_BASE = "RiChFiElD_Sergio_2026";

    
    /// Generates a random salt based on combinations of the SALT_BASE string
    
    public static string GenerateRandomSalt()
    {
        Random random = new Random();
        StringBuilder saltBuilder = new StringBuilder();

        // Generate random combinations by selecting random characters from SALT_BASE
        for (int i = 0; i < 16; i++)
        {
            int randomIndex = random.Next(SALT_BASE.Length);
            saltBuilder.Append(SALT_BASE[randomIndex]);
        }

        return saltBuilder.ToString();
    }

    
    /// Hashes a password using SHA-256 with a random salt derived from SALT_BASE
    /// Returns format: "salt$hash" for storage
    
    public static string HashPassword(string password)
    {
        string salt = GenerateRandomSalt();
        return HashPasswordWithSalt(password, salt);
    }

    
    /// Hashes a password with a specific salt (useful for data migration)
    /// Returns format: "salt$hash"
    
    public static string HashPasswordWithSalt(string password, string salt)
    {
        // Combine password and salt
        string passwordWithSalt = password + salt;

        // Create SHA-256 hash
        using (SHA256 sha256 = SHA256.Create())
        {
            byte[] hashedBytes = sha256.ComputeHash(Encoding.UTF8.GetBytes(passwordWithSalt));
            string hash = Convert.ToBase64String(hashedBytes);

            // Return salt and hash together for storage
            return $"{salt}${hash}";
        }
    }

    
    /// Verifies a password against a stored hash
    /// Stored hash format: "salt$hash"
    
    public static bool VerifyPassword(string password, string storedHash)
    {
        if (string.IsNullOrEmpty(storedHash) || !storedHash.Contains("$"))
            return false;

        // Extract salt and hash from stored value
        string salt = GetSaltOnly(storedHash);
        string storedHashOnly = GetHashOnly(storedHash);

        // Hashes the provided password with the extracted salt
        string passwordWithSalt = password + salt;
        using (SHA256 sha256 = SHA256.Create())
        {
            byte[] hashedBytes = sha256.ComputeHash(Encoding.UTF8.GetBytes(passwordWithSalt));
            string calculatedHash = Convert.ToBase64String(hashedBytes);

            // Compare the calculated hash with the stored hash
            return calculatedHash == storedHashOnly;
        }
    }

    
    /// Extracts only the salt portion from stored hash
    
    public static string GetSaltOnly(string storedHash)
    {
        if (storedHash.Contains("$"))
            return storedHash.Split('$')[0];
        return "";
    }

    
    /// Extracts only the hash portion from stored hash
    
    public static string GetHashOnly(string storedHash)
    {
        if (storedHash.Contains("$"))
            return storedHash.Split('$')[1];
        return "";
    }
}
