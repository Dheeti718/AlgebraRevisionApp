using System;
using System.Security.Cryptography.X509Certificates;
using Avalonia.Controls;
using Avalonia.Interactivity;
using Microsoft.Data.Sqlite;
using Views;

namespace AlgebraRevisionApp.Views;

public partial class QuizCompletionBase : Window
{
    // Variables to store the user's statistics for a topic
    public int questionCount = NumOfQuestionsWindow.QuestionCount;
    public int numberOfCorrect = MultipleChoiceBase.numberOfCorrect;

    public double percentage = (double)MultipleChoiceBase.numberOfCorrect / NumOfQuestionsWindow.QuestionCount * 100;

    // -----------------------------------------------------------------------------------------------
    // Method Name: QuizCompletionBase
    // Description: This is the constructor for the QuizCompletionBase class. It initializes the
    //              components of the quiz completion page and updates the user's quiz progress
    //              and accuracy statistics in the database.
    // -----------------------------------------------------------------------------------------------

    public QuizCompletionBase()
    {
        InitializeComponent();

        // Prevents this window from being resized
        this.CanResize = false;

        if (percentage >= 80)
        {
            completionMessage.Text = "Amazing Work!";
        }
        else if (percentage >= 50)
        {
            completionMessage.Text = "Well Done!";
        }
        else
        {
            completionMessage.Text = "Good Effort!";
        }

        maxScore.Text = Convert.ToString(questionCount);
        userScore.Text = Convert.ToString(numberOfCorrect);

        string path = "./algebrarevisionapp.db";

        using var connection = new SqliteConnection($"Data Source={path}");

        connection.Open();

        var command = connection.CreateCommand();

        // Checks if a record for the user and topic already exists in the UserMultipleChoiceQuizProgress table
        command.CommandText = "SELECT exists(SELECT 1 FROM UserMultipleChoiceQuizProgress WHERE UserId = $userId AND Topic = $topic) AS topic_record_exists";
        command.Parameters.AddWithValue("$userId", UserSession.Id);
        command.Parameters.AddWithValue("$topic", MultipleChoiceBase.topic);

        long topic_record_exists = (long)command.ExecuteScalar();

        // Clears parameters to prevent interference with future SQL commands
        command.Parameters.Clear();

        if (topic_record_exists == 0)
        {
            // Creates a new record in the UserMultipleChoiceQuizProgress table if a record for the topic doesn't already exist when the user completes a quiz
            command.CommandText = "INSERT INTO UserMultipleChoiceQuizProgress (UserId, EMA_Previous, Topic, Percentage, Counter) VALUES ($userId, $ema_previous, $topic, $percentage, $counter)";
            command.Parameters.AddWithValue("$userId", UserSession.Id);
            command.Parameters.AddWithValue("$topic", MultipleChoiceBase.topic);
            command.Parameters.AddWithValue("$ema_previous", 0);
            command.Parameters.AddWithValue("$percentage", percentage);
            command.Parameters.AddWithValue("$counter", 1);

            command.ExecuteNonQuery();

            command.Parameters.Clear();

            // Inserts the EMA_Latest value after the first quiz has been completed
            command.CommandText = "UPDATE UserMultipleChoiceQuizProgress SET EMA_Latest = $ema_latest WHERE UserId = $userId AND Topic = $topic";
            command.Parameters.AddWithValue("$userId", UserSession.Id);
            command.Parameters.AddWithValue("$topic", MultipleChoiceBase.topic);
            command.Parameters.AddWithValue("$ema_latest", Latest_EMA_Value(percentage, 0));

            command.ExecuteNonQuery();

            command.Parameters.Clear();
        }
        else
        {
            // Updates the counter for the number of times a quiz in that topic has been completed
            command.CommandText = "UPDATE UserMultipleChoiceQuizProgress SET Counter = Counter + 1 WHERE UserId = $userId AND Topic = $topic";
            command.Parameters.AddWithValue("$userId", UserSession.Id);
            command.Parameters.AddWithValue("$topic", MultipleChoiceBase.topic);

            command.ExecuteNonQuery();

            command.Parameters.Clear();

            // Assigns the value in EMA_Latest to the EMA_Previous field
            command.CommandText = "SELECT EMA_Latest FROM UserMultipleChoiceQuizProgress WHERE UserId = $userId AND Topic = $topic";
            command.Parameters.AddWithValue("$userId", UserSession.Id);
            command.Parameters.AddWithValue("$topic", MultipleChoiceBase.topic);

            double emaPrevious = (double)command.ExecuteScalar();

            command.Parameters.Clear();

            // Updates the EMA_Latest field in the table
            command.CommandText = "UPDATE UserMultipleChoiceQuizProgress SET EMA_Latest = $ema_latest, EMA_Previous = $ema_previous, Percentage = $percentage WHERE UserId = $userId AND Topic = $topic";
            command.Parameters.AddWithValue("$userId", UserSession.Id);
            command.Parameters.AddWithValue("$topic", MultipleChoiceBase.topic);
            command.Parameters.AddWithValue("$ema_latest", Latest_EMA_Value(percentage, emaPrevious));
            command.Parameters.AddWithValue("$ema_previous", emaPrevious);
            command.Parameters.AddWithValue("$percentage", percentage);

            command.ExecuteNonQuery();

            command.Parameters.Clear();
        }

        // Checks if a record for the user and date already exists in the UserMultipleChoiceQuizAccuracyPerDay table
        command.CommandText = "SELECT exists(SELECT 1 FROM UserMultipleChoiceQuizAccuracyPerDay WHERE UserId = $userId AND Date = $date) AS date_record_exists";
        command.Parameters.AddWithValue("$userId", UserSession.Id);
        command.Parameters.AddWithValue("$date", DateTime.Now.ToString("dd/MM/yyyy"));

        long date_record_exists = (long)command.ExecuteScalar();

        command.Parameters.Clear();

        if (date_record_exists == 0)
        {
            // Creates a new record in the UserMultipleChoiceQuizAccuracyPerDay table if a record for the date doesn't already exist when the user completes a quiz
            command.CommandText = "INSERT INTO UserMultipleChoiceQuizAccuracyPerDay (UserId, Date, NumOfQuestionsCorrect, NumOfQuestions) VALUES ($userId, $date, $numOfQuestionsCorrect, $numOfQuestions)";
            command.Parameters.AddWithValue("$userId", UserSession.Id);
            command.Parameters.AddWithValue("$date", DateTime.Now.ToString("dd/MM/yyyy"));
            command.Parameters.AddWithValue("$numOfQuestionsCorrect", numberOfCorrect);
            command.Parameters.AddWithValue("$numOfQuestions", questionCount);

            command.ExecuteNonQuery();

            command.Parameters.Clear();
        }
        else
        {
            // Updates the number of correct and total number of questions fields in the table
            command.CommandText = "UPDATE UserMultipleChoiceQuizAccuracyPerDay SET NumOfQuestionsCorrect = NumOfQuestionsCorrect + $numOfQuestionsCorrect, NumOfQuestions = NumOfQuestions + $numOfQuestions WHERE UserId = $userId AND Date = $date";
            command.Parameters.AddWithValue("$userId", UserSession.Id);
            command.Parameters.AddWithValue("$date", DateTime.Now.ToString("dd/MM/yyyy"));
            command.Parameters.AddWithValue("$numOfQuestionsCorrect", numberOfCorrect);
            command.Parameters.AddWithValue("$numOfQuestions", questionCount);

            command.ExecuteNonQuery();

            command.Parameters.Clear();
        }
    }

    // Returns to the Algebra homescreen when the home button is clicked
    private void HomeButtonClick(object? sender, RoutedEventArgs e)
    {
        var window = new AlgebraHomeScreen();
        window.Show();
        this.Close();
    }

    // -----------------------------------------------------------------------------------------------
    // Method Name: Latest_EMA_Value
    // Description: This method calculates the latest Exponential Moving Average (EMA) value based
    //              on the provided percentage and previous EMA value. It retrieves the counter value
    //              from the database to use in the EMA calculation formula.
    // -----------------------------------------------------------------------------------------------

    public double Latest_EMA_Value(double percentage, double emaPrevious)
    {
        string path = "./algebrarevisionapp.db";

        using var connection = new SqliteConnection($"Data Source={path}");

        connection.Open();

        var command = connection.CreateCommand();

        command.Parameters.Clear();

        // Obtains the value in the counter field of the topic that the user has completed
        command.CommandText = "SELECT Counter FROM UserMultipleChoiceQuizProgress WHERE UserId = $userId AND Topic = $topic";
        command.Parameters.AddWithValue("$userId", UserSession.Id);
        command.Parameters.AddWithValue("$topic", MultipleChoiceBase.topic);

        long Counter = (long)command.ExecuteScalar();

        command.Parameters.Clear();

        // Equation to calculate EMA which outputs a value which is returned
        return (percentage * (0.3 / (1 + Counter))) + (emaPrevious * (1 - (0.3 / (1 + Counter))));
    }
}
