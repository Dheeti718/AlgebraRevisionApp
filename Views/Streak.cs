using System;
using System.Text;
using System.Security.Cryptography;
using Microsoft.Data.Sqlite;
using System.IO;
using Microsoft.EntityFrameworkCore.Migrations.Operations;
using System.Globalization;

public static class Streak
{
    public static void StreakData()
    {
        // establishes connection to the database
        string path = "./algebrarevisionapp.db";

        using var connection = new SqliteConnection($"Data Source={path}");

        connection.Open();

        var command = connection.CreateCommand();
        
        DateTime yesterday = DateTime.Today.AddDays(-1);

        // checks if a record for the user exists in the Streak table
        command.CommandText = "SELECT exists(SELECT 1 FROM Streak WHERE UserId = $userId) AS record_exists";
        command.Parameters.AddWithValue("$userId", UserSession.Id);

        long streak_record_exists = (long)command.ExecuteScalar();

        command.Parameters.Clear();

        // streak record for the user doesn't exist in the Streak table
        if (streak_record_exists == 0)
        {
            string yesterdayString = yesterday.ToString("dd/MM/yyyy");
                    
            // creates a new record in the Streak table if a record doesn't exist for the current user
            // inserts the initial values into the record
            command.CommandText = "INSERT INTO Streak (UserId, CurrentStreak, HighestStreak, LastActiveDate) VALUES ($userId, $currentStreak, $highestStreak, $lastActiveDate)";
            command.Parameters.AddWithValue("$userId", UserSession.Id);
            command.Parameters.AddWithValue("$currentStreak", 0);
            command.Parameters.AddWithValue("$highestStreak", 0);
            command.Parameters.AddWithValue("$lastActiveDate", yesterdayString);

            command.ExecuteNonQuery();

            command.Parameters.Clear();
        }
        // streak record for the user exists in the Streak table
        else
        {
            var lastActiveDateFunc = SelectLastActiveDate();

            // checks if a record for today exists in the UserMultipleChoiceQuizAccuracyPerDay table i.e the user has completed a multiple choice question today
            command.CommandText = "SELECT exists(SELECT 1 FROM UserMultipleChoiceQuizAccuracyPerDay WHERE UserId = $userId AND Date = $date) AS day_record_exists";
            command.Parameters.AddWithValue("$userId", UserSession.Id);
            command.Parameters.AddWithValue("$date", DateTime.Now.ToString("dd/MM/yyyy"));

            long day_record_exists = (long)command.ExecuteScalar();

            command.Parameters.Clear();

            // record for today's date doesn't exist in the UserMultipleChoiceQuizAccuracyPerDay table
            if (day_record_exists == 0)
            {  
                // checks if the last active date is before yesterday's date
                if (lastActiveDateFunc.Date < yesterday.Date)
                {
                    command.CommandText = "UPDATE Streak SET CurrentStreak = 0 WHERE UserId = $userId";
                    command.Parameters.AddWithValue("$userId", UserSession.Id);

                    command.ExecuteNonQuery();

                    command.Parameters.Clear();
                }
            }
            // record for today's date exists in the UserMultipleChoiceQuizAccuracyPerDay table
            else
            {
                // checks if last active date is yesterday's date
                if (lastActiveDateFunc.Date == yesterday.Date)
                {
                    // increases the current streak by 1
                    command.CommandText = "UPDATE Streak SET CurrentStreak = CurrentStreak + 1, LastActiveDate = $todaysDate WHERE UserId = $userId";
                    command.Parameters.AddWithValue("$userId", UserSession.Id);
                    command.Parameters.AddWithValue("$todaysDate", DateTime.Now.ToString("dd/MM/yyyy"));

                    command.ExecuteNonQuery();

                    command.Parameters.Clear();
                }
                // checks if the last active date is older than yesterday's date 
                else if (lastActiveDateFunc.Date < yesterday.Date)
                {
                    // sets current streak to 1
                    command.CommandText = "UPDATE Streak SET CurrentStreak = 1 WHERE UserId = $userId";
                    command.Parameters.AddWithValue("$userId", UserSession.Id);

                    command.ExecuteNonQuery();

                    command.Parameters.Clear();
                }
            }
        }

        CurrentAndHighestStreak();
    }

    // function to select the last active date from the database
    // correctly formats the date and returns it
    public static DateTime SelectLastActiveDate()
    {
        // establishes connection to the database
        string path = "./algebrarevisionapp.db";

        using var connection = new SqliteConnection($"Data Source={path}");

        connection.Open();

        var cmd = connection.CreateCommand();

        // selects the date in the LastActiveDate field for the current user
        cmd.CommandText = "SELECT LastActiveDate FROM Streak WHERE UserId = $userId";
        cmd.Parameters.AddWithValue("$userId", UserSession.Id);

        var lastActiveDate = (string)cmd.ExecuteScalar();

        cmd.Parameters.Clear();

        // converts the date string into a DateTime with the format dd/MM/yyyy
        DateTime userLastActiveDate = DateTime.ParseExact(
            lastActiveDate,
            "dd/MM/yyyy",
            CultureInfo.InvariantCulture
        );

        return userLastActiveDate;
    }

    // function to check if the current streak is less than the highest streak in the streak table
    // updates the highest streak with the current streak if current streak is greater than the highest streak
    public static void CurrentAndHighestStreak()
    {
        // establishes connection to the database
        string path = "./algebrarevisionapp.db";

        using var connection = new SqliteConnection($"Data Source={path}");

        connection.Open();

        var userCmd = connection.CreateCommand();

        // selects the highest streak from the streak database 
        userCmd.CommandText = "SELECT HighestStreak FROM Streak WHERE UserId = $userId";
        userCmd.Parameters.AddWithValue("$userId", UserSession.Id);
                
        long highestStreakFromDatabase = (long)userCmd.ExecuteScalar();

        userCmd.Parameters.Clear();

        // selects the current streak from the streak database
        userCmd.CommandText = "SELECT CurrentStreak FROM Streak WHERE UserId = $userId";
        userCmd.Parameters.AddWithValue("$userId", UserSession.Id);
                
        long currentStreakFromDatabase = (long)userCmd.ExecuteScalar();

        userCmd.Parameters.Clear();

        if (currentStreakFromDatabase > highestStreakFromDatabase)
        {
            userCmd.CommandText = "UPDATE Streak SET HighestStreak = $currentStreak WHERE UserId = $userId";
            userCmd.Parameters.AddWithValue("$userId", UserSession.Id);
            userCmd.Parameters.AddWithValue("$currentStreak", currentStreakFromDatabase);

            userCmd.ExecuteNonQuery();

            userCmd.Parameters.Clear();
        }
    }
}