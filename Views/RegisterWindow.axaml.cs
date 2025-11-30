using System;
using Avalonia.Controls;
using Avalonia.Interactivity;
using Microsoft.Data.Sqlite;

namespace AlgebraRevisionApp.Views;

public partial class RegisterWindow : Window
{
    private string uniqueSalt;
    private string hashedPassword;
    public RegisterWindow()
    {
        InitializeComponent();

        // prevents this window from being resized
        this.CanResize = false;
    }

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

                    // checks whether the details entered by the user already exist in the database or not

                    var command = connection.CreateCommand();
                    command.CommandText = "SELECT COUNT(*) FROM Users WHERE Username = $username";
                    command.Parameters.AddWithValue("$username", usernameText);
                    command.Parameters.AddWithValue("$password", passwordText);

                    long count = (long)command.ExecuteScalar();

                    // inserts the details entered by the user into the database if it doesn't already exist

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
    
    // dispalys the login page when the login button is clicked
    private void LoginClicked(object? sender, RoutedEventArgs e)
    {
        var window = new MainWindow();
        window.Show();
        this.Close();
    }
}