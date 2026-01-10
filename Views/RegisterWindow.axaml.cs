using System;
using Avalonia.Controls;
using Avalonia.Interactivity;
using Microsoft.Data.Sqlite;

namespace AlgebraRevisionApp.Views;

// -----------------------------------------------------------------------------------------------
// Class Name: RegisterWindow
// Inherits: Window
// Description: This class represents the registration window where users can create a new account.
//              It handles user input, validates the data, and stores the new user information
//              securely in the database.
// -----------------------------------------------------------------------------------------------

public partial class RegisterWindow : Window
{
    private string uniqueSalt;
    private string hashedPassword;
    public RegisterWindow()
    {
        InitializeComponent();

        // Prevents this window from being resized
        this.CanResize = false;
    }

    // Button click to register the user by adding their details to the database when they click on the register button

    public void RegisterClick(object sender, RoutedEventArgs args)
    {
        var firstNameText = this.FindControl<TextBox>("firstNameTextbox")?.Text;
        var lastNameText = this.FindControl<TextBox>("lastNameTextbox")?.Text;
        var usernameText = this.FindControl<TextBox>("usernameTextbox")?.Text;
        var passwordText = this.FindControl<TextBox>("passwordTextbox")?.Text;
        var passwordTextConfirmation = this.FindControl<TextBox>("passwordTextboxConfirmation")?.Text;
        var messageBlock = this.FindControl<TextBlock>("message");

        if (sender is Button button)
        {
            // Validates that none of the textboxes are empty and that the password meets the criteria

            if (string.IsNullOrWhiteSpace(firstNameText) || string.IsNullOrWhiteSpace(lastNameText) || string.IsNullOrWhiteSpace(usernameText) || string.IsNullOrWhiteSpace(passwordText))
            {
                messageBlock.Text = "Invalid input";
            }
            else if (passwordText.Length < 8)
            {
                messageBlock.Text = "Password needs to be 8 or more characters";
            }
            else if (passwordText != passwordTextConfirmation)
            {
                messageBlock.Text = "Password does not match";
            }
            else
            {
                string path = "./algebrarevisionapp.db";

                using var connection = new SqliteConnection($"Data Source={path}");
                {
                    connection.Open();

                    // Checks whether the details entered by the user already exist in the database or not

                    var command = connection.CreateCommand();
                    command.CommandText = "SELECT COUNT(*) FROM Users WHERE Username = $username";
                    command.Parameters.AddWithValue("$username", usernameText);
                    command.Parameters.AddWithValue("$password", passwordText);

                    long count = (long)command.ExecuteScalar();

                    // Inserts the details entered by the user into the database if it doesn't already exist

                    if (count == 0)
                    {
                        uniqueSalt = Hash.CreateSalt();
                        hashedPassword = Hash.ComputeSha256Hash(passwordText, uniqueSalt);

                        var insertCommand = connection.CreateCommand();
                        insertCommand.CommandText = "INSERT INTO Users (FirstName, LastName, Username, Password, UniqueSalt) VALUES ($firstName, $lastName, $username, $password, $salt)";
                        insertCommand.Parameters.AddWithValue("$firstName", firstNameText);
                        insertCommand.Parameters.AddWithValue("$lastName", lastNameText);
                        insertCommand.Parameters.AddWithValue("$username", usernameText);
                        insertCommand.Parameters.AddWithValue("$password", hashedPassword);
                        insertCommand.Parameters.AddWithValue("$salt", uniqueSalt);

                        insertCommand.ExecuteNonQuery();

                        Console.WriteLine("UserAdded");

                        var window = new MainWindow();
                        window.Show();
                        this.Close();
                    }
                    else
                    {
                        messageBlock.Text = "Registration Unsuccessful. Username has already been used";
                    }
                }
            }
        }
    }
    
    // Displays the login page when the login button is clicked
    
    private void LoginClicked(object? sender, RoutedEventArgs e)
    {
        var window = new MainWindow();
        window.Show();
        this.Close();
    }
}