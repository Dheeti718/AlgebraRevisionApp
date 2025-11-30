using System;
using System.Security.Cryptography.X509Certificates;
using Avalonia;
using Avalonia.Animation;
using Avalonia.Animation.Easings;
using Avalonia.Controls;
using Avalonia.Input;
using Avalonia.Interactivity;
using Avalonia.Media;
using Avalonia.Metadata;
using Avalonia.Styling;
using Tmds.DBus.Protocol;
using System.Threading.Tasks;
using static Microsoft.EntityFrameworkCore.DbLoggerCategory.Database;
using Microsoft.Data.Sqlite;
using Avalonia.Media.Imaging;
using System.IO;
using System.Collections.Generic;
using Avalonia.Platform;


namespace AlgebraRevisionApp.Views;

// Flashcards page which opens up when the user clicks on the flashcards section on the homescreen window

public partial class FlashcardsWindow : Window
{
    public bool easyIsClicked = false;
    public bool moderateIsClicked = false;
    public bool difficultIsClicked = false;
    public bool isFlipped = false;

    public long score;
    public long easyDb;
    public long moderateDb;
    public long difficultDb;
    public long idOfTopElement;

    // function to retrieve the next flashcard and display it when the next button is clicked
    private void NewFlashcard()
    {
        // variable initialisation 
        score = 0;
        easyDb = 0;
        moderateDb = 0;
        difficultDb = 0;
        idOfTopElement++;

        // establishes connection to the database
        string path = "./algebrarevisionapp.db";

        using var connection = new SqliteConnection($"Data Source={path}");

        connection.Open();

        var command = connection.CreateCommand();

        // pop the id of the flashcard from the stack to be used
        idOfTopElement = HomeScreenWindow.StackOfFlashcards.Pop()[0];

        command.Parameters.Clear();

        // reads the data from the UserFlashcard table and assigns the values to the variables created 
        command.CommandText = "SELECT Score, Easy, Moderate, Difficult FROM UserFlashcard WHERE UserId = $UserId AND FlashcardId = $FlashcardId";
        command.Parameters.AddWithValue("$UserId", UserSession.Id);
        command.Parameters.AddWithValue("$FlashcardId", idOfTopElement);

        using (var reader = command.ExecuteReader())
        {
            // reads each field in the record one by one
            while (reader.Read())
            {
                score = reader.GetInt64(0);
                easyDb = reader.GetInt64(1);
                moderateDb = reader.GetInt64(2);
                difficultDb = reader.GetInt64(3);
            }
        }

        command.Parameters.Clear();

        // retrieves the flashcard question from the Flashcard table based on the first FlashcardId on the stack
        command.CommandText = "SELECT FlashcardQuestion FROM Flashcard WHERE Id = $idOfTopElement";
        command.Parameters.AddWithValue("$idOfTopElement", idOfTopElement);

        // displays 'No question found' if the record is not found
        FrontText.Text = command.ExecuteScalar()?.ToString() ?? "No question found";

        command.Parameters.Clear();
        
        // retrieves the flashcard answer (path to the image) from the Flashcard table based on the first FlashcardId on the stack
        command.CommandText = "SELECT FlashcardAnswer FROM Flashcard WHERE Id = $idOfTopElement";
        command.Parameters.AddWithValue("$idOfTopElement", idOfTopElement);

        // stores the path to the flashcard answer in a variable
        string relativeImagePath = (string)command.ExecuteScalar();
        string projectRoot = AppDomain.CurrentDomain.BaseDirectory;
        string absolutePath = Path.Combine(projectRoot, relativeImagePath);

        // exception handling - checks whether the path exists
        if (File.Exists(absolutePath))
        {
            // displays the image of the flashcard answer on the reverse side of the flashcard 
            BackImage.Source = new Bitmap(absolutePath);
        }
        else
        {
            // returns a message if the path doesn't exist
            Console.WriteLine($"Image not found at: {absolutePath}");
        }

        command.Parameters.Clear();

        // disables the next button until one of the self-assessment buttons is clicked 
        next.IsEnabled = false;

    }
    public FlashcardsWindow()
    {
        InitializeComponent();

        // prevents this window from being resized
        this.CanResize = false;

        // establishes connection to the database
        string path = "./algebrarevisionapp.db";

        using var connection = new SqliteConnection($"Data Source={path}");

        connection.Open();

        var command = connection.CreateCommand();

        NewFlashcard();
    }

    // sets the background colour of the button based on which button is clicked
    // inputs the contents of the button selected into a variable to allow checking of the answer

    private void HomeButtonClick(object? sender, RoutedEventArgs e)
    {
        var window = new HomeScreenWindow();
        window.Show();
        this.Close();
    }

    // moves to the next flashcard when the next button is clicked 
    private void NextButtonClick(object? sender, RoutedEventArgs e)
    {
        // establishes connection to the database
        string path = "./algebrarevisionapp.db";

        using var connection = new SqliteConnection($"Data Source={path}");
        
        connection.Open();

        var command = connection.CreateCommand();

        command.Parameters.Clear();

        // updates the score and the easy, moderate, difficult fields in the UserFlashcard table based on the user's self assessment of the flashcard

        if (easyIsClicked == true)
        {
            score += 2;
            
            command.CommandText = "UPDATE UserFlashcard SET Easy = Easy + 1 WHERE UserId = $UserId AND FlashcardId = $FlashcardId";
            command.Parameters.AddWithValue("$UserId", UserSession.Id);
            command.Parameters.AddWithValue("$FlashcardId", idOfTopElement);

            command.ExecuteNonQuery();

            command.Parameters.Clear();

            // checks if the value of the progress score in the UserFlashcard is less than 1 if the easy button is clicked
            command.CommandText = "SELECT ProgressScore FROM UserFlashcard WHERE UserId = $UserId AND FlashcardId = $FlashcardId";
            command.Parameters.AddWithValue("$UserId", UserSession.Id);
            command.Parameters.AddWithValue("$FlashcardId", idOfTopElement);

            // increases the value of the progress score by 0.1 in the UserFlashcard table if progress score is less than 1 
            if ((double)command.ExecuteScalar() < 1)
            {
                command.Parameters.Clear();

                command.CommandText = "UPDATE UserFlashcard SET ProgressScore = ProgressScore + 0.1 WHERE UserId = $UserId AND FlashcardId = $FlashcardId";
                command.Parameters.AddWithValue("$UserId", UserSession.Id);
                command.Parameters.AddWithValue("$FlashcardId", idOfTopElement);

                command.ExecuteNonQuery();
            }
        }
        else if (moderateIsClicked == true)
        {
            score += 1;
            
            command.CommandText = "UPDATE UserFlashcard SET Moderate = Moderate + 1 WHERE $UserId = UserId AND $FlashcardId = FlashcardId";
            command.Parameters.AddWithValue("$UserId", UserSession.Id);
            command.Parameters.AddWithValue("$FlashcardId", idOfTopElement);

            command.ExecuteNonQuery();
        }
        else if (difficultIsClicked == true)
        {
            score += 0;

            command.CommandText = "UPDATE UserFlashcard SET Difficult = Difficult + 1 WHERE UserId = $UserId AND FlashcardId = $FlashcardId";
            command.Parameters.AddWithValue("$UserId", UserSession.Id);
            command.Parameters.AddWithValue("$FlashcardId", idOfTopElement);

            command.ExecuteNonQuery();
        }

        command.Parameters.Clear();

        command.CommandText = "INSERT INTO UserFlashcard (UserId, FlashcardId, Score) VALUES ($UserId, $FlashcardId, $Score) ON CONFLICT (UserId, FlashcardId) DO UPDATE SET Score = excluded.Score";
        command.Parameters.AddWithValue("$UserId", UserSession.Id);
        command.Parameters.AddWithValue("$FlashcardId", idOfTopElement);
        command.Parameters.AddWithValue("$Score", score);

        command.ExecuteNonQuery();

        // displayes the next flashcard
        NewFlashcard();

        // resets the easy, moderate and difficult self assessment buttons
        easyIsClicked = false;
        easy.Background = Brushes.White;
        easy.Foreground = Brushes.Black;

        moderateIsClicked = false;
        moderate.Background = Brushes.White;
        moderate.Foreground = Brushes.Black;

        difficultIsClicked = false;
        difficult.Background = Brushes.White;
        difficult.Foreground = Brushes.Black;

        // flips the card back to the question when the next button is clicked
        if (isFlipped == true)
        {
            FrontText.IsVisible = isFlipped;
            TapToFlip.IsVisible = isFlipped;
            BackImage.IsVisible = !isFlipped;
            isFlipped = false;
        }
    }
    
    // handles the background and foreground colour of the easy button when clicked
    private void EasyButtonClick(object? sender, RoutedEventArgs e)
    {
        if (moderateIsClicked == true)
        {
            moderateIsClicked = false;
            moderate.Background = Brushes.White;
            moderate.Foreground = Brushes.Black;
        }
        if (difficultIsClicked == true)
        {
            difficultIsClicked = false;
            difficult.Background = Brushes.White;
            difficult.Foreground = Brushes.Black;
        }

        easyIsClicked = true;
        easy.Background = Brushes.Green;
        easy.Foreground = Brushes.White;

        // enables the next button when this button is clicked
        next.IsEnabled = true;
    }

    // handles the background and foreground colour of the moderate button when clicked
    private void ModerateButtonClick(object? sender, RoutedEventArgs e)
    {
        if (easyIsClicked == true)
        {
            easyIsClicked = false;
            easy.Background = Brushes.White;
            easy.Foreground = Brushes.Black;
        }
        if (difficultIsClicked == true)
        {
            difficultIsClicked = false;
            difficult.Background = Brushes.White;
            difficult.Foreground = Brushes.Black;
        }

        moderateIsClicked = true;
        moderate.Background = Brushes.Orange;
        moderate.Foreground = Brushes.White;

        // enables the next button when this button is clicked
        next.IsEnabled = true;
    }

    // handles the background and foreground colour of the difficult button when clicked
    private void DifficultButtonClick(object? sender, RoutedEventArgs e)
    {
        if (easyIsClicked == true)
        {
            easyIsClicked = false;
            easy.Background = Brushes.White;
            easy.Foreground = Brushes.Black;
        }
        if (moderateIsClicked == true)
        {
            moderateIsClicked = false;
            moderate.Background = Brushes.White;
            moderate.Foreground = Brushes.Black;
        }

        difficultIsClicked = true;
        difficult.Background = Brushes.Red;
        difficult.Foreground = Brushes.White;

        // enables the next button when this button is clicked
        next.IsEnabled = true;
    }

    // flips the flashcard around when it is clicked
    private void OnCardClicked(object? sender, RoutedEventArgs e)
    {
        isFlipped = !isFlipped;
        FrontText.IsVisible = !isFlipped;
        TapToFlip.IsVisible = !isFlipped;
        BackImage.IsVisible = isFlipped;
    }
}