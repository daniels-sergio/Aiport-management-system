using System;
using System.Collections.Generic;

// Base User class demonstrating inheritance
abstract class User
{ 
    public int UserId { get; set; }
    public string Username { get; private set; }
    public string PasswordHash { get; private set; }
    public string Role { get; protected set; }
    public string Email { get; set; }
    public string FirstName { get; set; }
    public string LastName { get; set; }
    public DateTime CreatedAt { get; set; }

    public User(int userId, string username, string passwordHash, string role, string email, string firstName, string lastName)
    {
        UserId = userId;
        Username = username;
        PasswordHash = passwordHash;
        Role = role;
        Email = email;
        FirstName = firstName;
        LastName = lastName;
        CreatedAt = DateTime.Now;
    }

    // Polymorphic method - implemented differently for each role
    public abstract void DisplayDashboard();

    // Encapsulation - password verification through method and not just directly comparing strings
    public bool VerifyPassword(string inputPassword)
    {
        // In production, use proper hashing. For demo, comparing directly
        return PasswordHash == inputPassword;
    }

    public virtual string GetDisplayName()
    {
        return $"{FirstName} {LastName}";
    }
}