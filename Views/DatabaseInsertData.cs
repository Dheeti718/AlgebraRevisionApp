using Microsoft.Data.Sqlite;
using System;
using System.Security.Cryptography;
using System.Text;

namespace AlgebraRevisionApp.Database
{
    public static class DatabaseInsertData
    {
        // private const string ConnectionString = "Data Source=./appformathsrevision.db";

        // Hash a password for secure storage
        // private static string HashPassword(string password)
        // {
        //     using var sha256 = SHA256.Create();
        //     byte[] bytes = sha256.ComputeHash(Encoding.UTF8.GetBytes(password));
        //     return Convert.ToBase64String(bytes);
        // }

        // public static bool Register(string firstName, string lastName, string username, string password)
        // {
        //     using var connection = new SqliteConnection(ConnectionString);
        //     connection.Open();

        //     var command = connection.CreateCommand();
        //     command.CommandText = "INSERT INTO Users (FirstName, LastName, Username, Password) VALUES ($firstName, $lastName, $username, $password)";
        //     command.Parameters.AddWithValue("$firstName", firstName);
        //     command.Parameters.AddWithValue("$lastName", lastName);
        //     command.Parameters.AddWithValue("$username", username);
        //     command.Parameters.AddWithValue("$password", password);

        //     try
        //     {
        //         command.ExecuteNonQuery();
        //         return true;
        //     }
        //     catch (SqliteException)
        //     {
        //         return false; // username already exists
        //     }
        // }

        // public static bool Login(string username, string password)
        // {
        //     using var connection = new SqliteConnection(ConnectionString);
        //     connection.Open();

        //     var command = connection.CreateCommand();
        //     command.CommandText = "SELECT PasswordHash FROM Users WHERE Username = $username";
        //     command.Parameters.AddWithValue("$username", username);

        //     using var reader = command.ExecuteReader();
        //     if (reader.Read())
        //     {
        //         string storedHash = reader.GetString(0);
        //         string enteredHash = password;
        //         return storedHash == enteredHash;
        //     }
        //     return false;
        // }

        // inserting dummy data for testing purposes
        public static void AddTestUsers()
        {
            // string path = System.IO.Path.Combine(
            // Environment.GetFolderPath(Environment.SpecialFolder.MyDocuments),
            // "appformathsrevision.db"
            // );

            // using var connection = new SqliteConnection(ConnectionString);
            // connection.Open();

            // string path = "./appformathsrevision.db"; // relative to project folder
            // using var connection = new SqliteConnection($"Data Source={path}");
            // connection.Open();

            // var users = new[]
            // {
            //     new { Username = "Alice", Password = "pass123" },
            //     new { Username = "Bob", Password = "password" },
            //     new { Username = "Charlie", Password = "abc123" }
            // };

            // foreach (var user in users)
            // {
            //     var command = connection.CreateCommand();
            //     command.CommandText = "INSERT OR IGNORE INTO Users (Username, Password) VALUES ($username, $password)";
            //     command.Parameters.AddWithValue("$username", user.Username);
            //     command.Parameters.AddWithValue("$password", user.Password);
            //     command.ExecuteNonQuery();
            // }

            // Console.WriteLine("DB path: " + System.IO.Path.GetFullPath("appformathsrevision.db"));
            // Console.WriteLine("Dummy users added");
        }

    }
}