using System;
using Avalonia.Controls;
using Avalonia.Interactivity;
using Microsoft.Data.Sqlite;
namespace AlgebraRevisionApp.Views;

public partial class MainWindow : Window
{
    private string hashedUserInputPassword;
    public MainWindow()
    {
        InitializeComponent();
    }

    public void LoginClick(object sender, RoutedEventArgs args)
    {
        var usernameText = this.FindControl<TextBox>("usernameTextbox")?.Text;
        var passwordText = this.FindControl<TextBox>("passwordTextbox")?.Text;
        var messageBlock = this.FindControl<TextBlock>("message");

        //string usernameText = usernameTextbox.Text;
        //string passwordText = passwordTextbox.Text;

        // verifies that the input entered by the user is valid and displayes a message accordingly


        // if (sender is Button button)
        // {
        //     if (usernameText == "admin" && passwordText == "admin")
        //     {
        //         messageBlock.Text = "Login Successful";
        //         var window = new HomeScreenWindow();
        //         window.Show();
        //         this.Close();
        //     }
        //     else
        //     {
        //         messageBlock.Text = "Login Unsuccessful";
        //     }
        // }

        if (sender is Button button)
        {
            // checks if the textboxes aren't empty
            if (usernameText == null || passwordText == null)
            {
                messageBlock.Text = "Invalid input";
            }
            else
            {
                // establishes connection to the database
                string path = "./appformathsrevision.db";

                using var connection = new SqliteConnection($"Data Source={path}");

                connection.Open();

                var command = connection.CreateCommand();

                // checks if a record with the username inputted by the user exists
                command.CommandText = "SELECT COUNT(*) FROM Users WHERE Username = $username";
                command.Parameters.AddWithValue("$username", usernameText);

                long count = (long)command.ExecuteScalar();

                command.Parameters.Clear();

                if (count > 0)
                {
                    // retrieves the unique salt from the database 
                    command.CommandText = "SELECT UniqueSalt FROM Users WHERE Username = $username";
                    command.Parameters.AddWithValue("$username", usernameText);

                    string userSalt = (string)command.ExecuteScalar();

                    command.Parameters.Clear();

                    // hash function to hash the string inputted by the user along with the salt
                    hashedUserInputPassword = Hash.ComputeSha256Hash(passwordText, userSalt);

                    command.CommandText = "SELECT Password FROM Users WHERE Username = $username";
                    command.Parameters.AddWithValue("$username", usernameText);

                    string passwordFromDatabase = (string)command.ExecuteScalar();

                    command.Parameters.Clear();
                    
                    // checks if the hashed string inputted by the user along with the salt matches the hashed password stored in the database
                    if (hashedUserInputPassword == passwordFromDatabase)
                    {
                        messageBlock.Text = "Login Successful";

                        command.CommandText = "SELECT Id FROM Users WHERE Username = $username AND Password = $password";
                        command.Parameters.AddWithValue("$username", usernameText);
                        command.Parameters.AddWithValue("$password", hashedUserInputPassword);
                        UserSession.Id = (long)command.ExecuteScalar();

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

    private void SignUpClicked(object? sender, RoutedEventArgs e)
    {
        var window = new RegisterWindow();
        window.Show();
        this.Close();
    }
}