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

    // function to retrieve the next flashcard and display it 
    private void NewFlashcard()
    {
        score = 0;
        easyDb = 0;
        moderateDb = 0;
        difficultDb = 0;
        idOfTopElement++;

        string path = "./appformathsrevision.db";

        using var connection = new SqliteConnection($"Data Source={path}");

        connection.Open();

        var command = connection.CreateCommand();

        // pop id of flashcards from the stack to be used
        idOfTopElement = HomeScreenWindow.StackOfFlashcards.Pop()[0];
        //Console.WriteLine(idOfTopElement);

        command.Parameters.Clear();

        command.Parameters.Clear();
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

        // retrieves the flashcard question from the Flashcards table based on the first Id on the stack
        command.CommandText = "SELECT FlashcardQuestion FROM Flashcards WHERE Id = $idOfTopElement";
        command.Parameters.AddWithValue("$idOfTopElement", idOfTopElement);
        FrontText.Text = command.ExecuteScalar()?.ToString() ?? "No question found";

        command.Parameters.Clear();
        
        // retrieves the flashcard answer from the Flashcards table based on the first Id on the stack
        command.CommandText = "SELECT FlashcardAnswer FROM Flashcards WHERE Id = $idOfTopElement";
        command.Parameters.AddWithValue("$idOfTopElement", idOfTopElement);
        string relativeImagePath = (string)command.ExecuteScalar();
        string projectRoot = AppDomain.CurrentDomain.BaseDirectory;
        string absolutePath = Path.Combine(projectRoot, relativeImagePath);

        // exception handling - checks whether the path exists and returns a message if the path doesn't exist
        if (File.Exists(absolutePath))
        {
            BackImage.Source = new Bitmap(absolutePath);
        }
        else
        {
            Console.WriteLine($"Image not found at: {absolutePath}");
        }

        command.Parameters.Clear();

        next.IsEnabled = false;

    }
    public FlashcardsWindow()
    {
        InitializeComponent();

        // establishes connection to the database
        string path = "./appformathsrevision.db";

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

    // moves to the next flashcard when clicked 
    private void NextButtonClick(object? sender, RoutedEventArgs e)
    {
        string path = "./appformathsrevision.db";

        using var connection = new SqliteConnection($"Data Source={path}");
        
        connection.Open();

        var command = connection.CreateCommand();

        command.Parameters.Clear();

        if (easyIsClicked == true)
        {
            score += 2;
            
            command.CommandText = "UPDATE UserFlashcard SET Easy = Easy + 1 WHERE UserId = $UserId AND FlashcardId = $FlashcardId";
            command.Parameters.AddWithValue("$UserId", UserSession.Id);
            command.Parameters.AddWithValue("$FlashcardId", idOfTopElement);

            command.ExecuteNonQuery();

            command.Parameters.Clear();

            command.CommandText = "SELECT ProgressScore FROM UserFlashcard WHERE UserId = $UserId AND FlashcardId = $FlashcardId";
            command.Parameters.AddWithValue("$UserId", UserSession.Id);
            command.Parameters.AddWithValue("$FlashcardId", idOfTopElement);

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
    
    // handles the background and foreground colour of the incorrect button when clicked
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

        next.IsEnabled = true;
    }

    // handles the background and foreground colour of the correct button when clicked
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

        next.IsEnabled = true;
    }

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

        next.IsEnabled = true;
    }

    // flips the flashcard around when clicked
    private void OnCardClicked(object? sender, RoutedEventArgs e)
    {
        isFlipped = !isFlipped;
        FrontText.IsVisible = !isFlipped;
        TapToFlip.IsVisible = !isFlipped;
        BackImage.IsVisible = isFlipped;
    }
}