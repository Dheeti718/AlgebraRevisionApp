using System;
using System.Security.Cryptography.X509Certificates;
using Avalonia.Controls;
using Avalonia.Interactivity;
using Microsoft.Data.Sqlite;
using Views;

namespace AlgebraRevisionApp.Views;

public partial class QuizCompletionBase : Window
{
    // variables to store the user's statistics for a topic
    public int questionCount = NumOfQuestionsWindow.QuestionCount;
    public int numberOfCorrect = MultipleChoiceBase.numberOfCorrect;

    public double percentage = (double)MultipleChoiceBase.numberOfCorrect / NumOfQuestionsWindow.QuestionCount * 100;
    public QuizCompletionBase()
    {
        InitializeComponent();

        maxScore.Text = Convert.ToString(questionCount);
        userScore.Text = Convert.ToString(numberOfCorrect);

        string path = "./algebrarevisionapp.db";

        using var connection = new SqliteConnection($"Data Source={path}");

        connection.Open();

        var command = connection.CreateCommand();

        command.CommandText = "SELECT exists(SELECT 1 FROM UserMultipleChoiceQuizProgress WHERE UserId = $userId AND Topic = $topic) AS record_exists";
        command.Parameters.AddWithValue("$userId", UserSession.Id);
        command.Parameters.AddWithValue("$topic", MultipleChoiceBase.topic);

        long record_exists = (long)command.ExecuteScalar();

        command.Parameters.Clear();

        if (record_exists == 0)
        {
            // creates a new record in the database if a record for the topic doesn't already exist when the user completes a quiz
            command.CommandText = "INSERT INTO UserMultipleChoiceQuizProgress (UserId, Date, EMA_Previous, Topic, Percentage, Counter) VALUES ($userId, $date, $ema_previous, $topic, $percentage, $counter)";
            command.Parameters.AddWithValue("$userId", UserSession.Id);
            command.Parameters.AddWithValue("$topic", MultipleChoiceBase.topic);
            command.Parameters.AddWithValue("$ema_previous", 0);
            command.Parameters.AddWithValue("$date", DateTime.Now.ToString("r"));
            command.Parameters.AddWithValue("$percentage", percentage);
            command.Parameters.AddWithValue("$counter", 1);

            command.ExecuteNonQuery();

            command.Parameters.Clear();

            // inserts the EMA_Latest value after the first quiz has been completed
            command.CommandText = "UPDATE UserMultipleChoiceQuizProgress SET EMA_Latest = $ema_latest WHERE UserId = $userId AND Topic = $topic";
            command.Parameters.AddWithValue("$userId", UserSession.Id);
            command.Parameters.AddWithValue("$topic", MultipleChoiceBase.topic);
            command.Parameters.AddWithValue("$ema_latest", Latest_EMA_Value(percentage, 0));

            command.ExecuteNonQuery();

            command.Parameters.Clear();
        }
        else
        {
            // updates the counter for the number of times a quiz in that topic has been completed
            command.CommandText = "UPDATE UserMultipleChoiceQuizProgress SET Counter = Counter + 1 WHERE UserId = $userId AND Topic = $topic";
            command.Parameters.AddWithValue("$userId", UserSession.Id);
            command.Parameters.AddWithValue("$topic", MultipleChoiceBase.topic);

            command.ExecuteNonQuery();

            // assigns the value in EMA_Latest to the EMA_Previous field
            command.CommandText = "SELECT EMA_Latest FROM UserMultipleChoiceQuizProgress WHERE UserId = $userId AND Topic = $topic";

            double emaPrevious = (double)command.ExecuteScalar();

            command.Parameters.Clear();

            // updates the EMA_Latest field in the table
            command.CommandText = "UPDATE UserMultipleChoiceQuizProgress SET EMA_Latest = $ema_latest, EMA_Previous = $ema_previous, Percentage = $percentage WHERE UserId = $userId AND Topic = $topic";
            command.Parameters.AddWithValue("$userId", UserSession.Id);
            command.Parameters.AddWithValue("$topic", MultipleChoiceBase.topic);
            command.Parameters.AddWithValue("$ema_latest", Latest_EMA_Value(percentage, emaPrevious));
            command.Parameters.AddWithValue("$ema_previous", emaPrevious);
            command.Parameters.AddWithValue("$percentage", percentage);

            command.ExecuteNonQuery();

            command.Parameters.Clear();
        }

        Console.WriteLine("Progress added to database");
    }

    // returns to the Algebra homescreen when the home button is clicked
    private void HomeButtonClick(object? sender, RoutedEventArgs e)
    {
        var window = new AlgebraHomeScreen();
        window.Show();
        this.Close();
    }

    // function to calculate the EMA_Latest value
    public double Latest_EMA_Value(double percentage, double emaPrevious)
    {
        string path = "./algebrarevisionapp.db";

        using var connection = new SqliteConnection($"Data Source={path}");

        connection.Open();

        var command = connection.CreateCommand();

        command.Parameters.Clear();

        // obtains the value in the counter field of the topic that the user has completed
        command.CommandText = "SELECT Counter FROM UserMultipleChoiceQuizProgress WHERE UserId = $userId AND Topic = $topic";
        command.Parameters.AddWithValue("$userId", UserSession.Id);
        command.Parameters.AddWithValue("$topic", MultipleChoiceBase.topic);

        long Counter = (long)command.ExecuteScalar();

        command.Parameters.Clear();

        // equation to calculate EMA which outputs a value which is returned
        return (percentage * (0.3 / (1 + Counter))) + (emaPrevious * (1 - (0.3 / (1 + Counter))));
    }
}
