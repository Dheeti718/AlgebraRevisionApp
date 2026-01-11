using System;
using Avalonia.Controls;
using Avalonia.Interactivity;
using Microsoft.Data.Sqlite;
using Microsoft.EntityFrameworkCore.Diagnostics;
namespace AlgebraRevisionApp.Views;

// -----------------------------------------------------------------------------------------------
// Class Name: MainWindow
// Inherits: Window
// Description: This class represents the main window of the application, which serves as the login
//              screen. It handles user authentication by verifying the provided username and password
//              against the stored credentials in the database. If the login is successful, it opens
//              the HomeScreenWindow. It also provides a link to the registration window for new users.
// -----------------------------------------------------------------------------------------------

public partial class MainWindow : Window
{
    private string hashedUserInputPassword;
    public MainWindow()
    {
        InitializeComponent();

        // Prevents this window from being resized
        this.CanResize = false;
    }

    // Button click to authenticate user login

    public void LoginClick(object sender, RoutedEventArgs args)
    {
        var usernameText = this.FindControl<TextBox>("usernameTextbox")?.Text;
        var passwordText = this.FindControl<TextBox>("passwordTextbox")?.Text;
        var messageBlock = this.FindControl<TextBlock>("message");

        if (sender is Button button)
        {
            // Checks if the textboxes aren't empty
            if (usernameText == null || passwordText == null)
            {
                messageBlock.Text = "Invalid input";
            }
            else
            {
                // Establishes connection to the database
                string path = "./algebrarevisionapp.db";

                using var connection = new SqliteConnection($"Data Source={path}");

                connection.Open();

                var command = connection.CreateCommand();

                // Checks if a record with the username inputted by the user exists
                command.CommandText = "SELECT COUNT(*) FROM Users WHERE Username = $username";
                command.Parameters.AddWithValue("$username", usernameText);

                long count = (long)command.ExecuteScalar();

                command.Parameters.Clear();

                if (count > 0)
                {
                    // Retrieves the unique salt from the database 
                    command.CommandText = "SELECT UniqueSalt FROM Users WHERE Username = $username";
                    command.Parameters.AddWithValue("$username", usernameText);

                    string userSalt = (string)command.ExecuteScalar();

                    command.Parameters.Clear();

                    // Hash function to hash the string inputted by the user along with the salt
                    hashedUserInputPassword = Hash.ComputeSha256Hash(passwordText, userSalt);

                    // Retrieves the password stored in the password field in the database for the user
                    command.CommandText = "SELECT Password FROM Users WHERE Username = $username";
                    command.Parameters.AddWithValue("$username", usernameText);

                    string passwordFromDatabase = (string)command.ExecuteScalar();

                    command.Parameters.Clear();
                    
                    // Checks if the hashed string inputted by the user along with the salt matches the hashed password stored in the database
                    if (hashedUserInputPassword == passwordFromDatabase)
                    {
                        messageBlock.Text = "Login Successful";

                        // Retrieves from the database and assigns the Id of the user to UserSession.Id 
                        command.CommandText = "SELECT Id FROM Users WHERE Username = $username AND Password = $password";
                        command.Parameters.AddWithValue("$username", usernameText);
                        command.Parameters.AddWithValue("$password", hashedUserInputPassword);
                        UserSession.Id = (long)command.ExecuteScalar();

                        command.Parameters.Clear();

                        command.CommandText = "INSERT OR IGNORE INTO Streak (UserId, CurrentStreak, HighestStreak) VALUES ($userId, $currentStreak, $highestStreak)";
                        command.Parameters.AddWithValue("$userId", UserSession.Id);
                        command.Parameters.AddWithValue("$currentStreak", 0);
                        command.Parameters.AddWithValue("$highestStreak", 0);

                        command.ExecuteNonQuery();

                        var window = new HomeScreenWindow();
                        window.Show();
                        this.Close();
                    }
                    else
                    {
                        messageBlock.Text = "Incorrect username or password";
                    }
                }
                else
                {
                    messageBlock.Text = "Incorrect username or password";
                }
                
            }
        }
    }

    // Button which opens the user registration page when clicked
    private void SignUpClicked(object? sender, RoutedEventArgs e)
    {
        var window = new RegisterWindow();
        window.Show();
        this.Close();
    }
}