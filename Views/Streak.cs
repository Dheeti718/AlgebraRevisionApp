using System;
using System.Text;
using System.Security.Cryptography;
using Microsoft.Data.Sqlite;
using System.IO;
using Microsoft.EntityFrameworkCore.Migrations.Operations;

public static class Streak
{
    public static void StreakData()
    {
        // establishes connection to the database
        string path = "./algebrarevisionapp.db";

        using var connection = new SqliteConnection($"Data Source={path}");

        connection.Open();

        var command = connection.CreateCommand();

        // checks if a record for the user exists in the Streak table
        command.CommandText = "SELECT exists(SELECT 1 FROM Streak WHERE UserId = $userId) AS record_exists";
        command.Parameters.AddWithValue("$userId", UserSession.Id);

        long streak_record_exists = (long)command.ExecuteScalar();

        command.Parameters.Clear();

        // checks if a record for today exists in the UserMultipleChoiceQuizAccuracyPerDay table i.e the user has completed a multiple choice question today
        command.CommandText = "SELECT exists(SELECT 1 FROM UserMultipleChoiceQuizAccuracyPerDay WHERE UserId = $userId AND Date = $date) AS day_record_exists";
        command.Parameters.AddWithValue("$userId", UserSession.Id);
        command.Parameters.AddWithValue("$date", DateTime.Now.ToString("dd/MM/yyyy"));

        long day_record_exists = (long)command.ExecuteScalar();

        command.Parameters.Clear();

        if (streak_record_exists == 1 && day_record_exists == 1)
        {
            command.Parameters.Clear();
            
            // selects the date in the LastAciveDate field for the current user
            command.CommandText = "SELECT LastActiveDate FROM Streak WHERE UserId = $userId";
            command.Parameters.AddWithValue("$userId", UserSession.Id);
            var lastActiveDate = (string)command.ExecuteScalar();

            command.Parameters.Clear();

            if (lastActiveDate != DateTime.Now.ToString("dd/MM/yyyy"))
            {
                // updates the current streak in the Streak table if the last active date is not set to todays date 
                command.CommandText = "UPDATE Streak SET CurrentStreak = CurrentStreak + 1, LastActiveDate = $lastActiveDate WHERE UserId = $userId";
                command.Parameters.AddWithValue("$userId", UserSession.Id);
                command.Parameters.AddWithValue("$lastActiveDate", DateTime.Now.ToString("dd/MM/yyyy"));

                command.ExecuteNonQuery();

                command.Parameters.Clear();

                // checks if the highest streak is greater than the current streak
                // updates the highest streak with the current streak if current streak is greater than the highest streak

                command.CommandText = "SELECT HighestStreak FROM Streak WHERE UserId = $userId";
                command.Parameters.AddWithValue("$userId", UserSession.Id);
                
                long highestStreakFromDatabase = (long)command.ExecuteScalar();

                command.Parameters.Clear();

                command.CommandText = "SELECT CurrentStreak FROM Streak WHERE UserId = $userId";
                command.Parameters.AddWithValue("$userId", UserSession.Id);
                
                long currentStreakFromDatabase = (long)command.ExecuteScalar();

                if (currentStreakFromDatabase > highestStreakFromDatabase)
                {
                    command.Parameters.Clear();

                    command.CommandText = "UPDATE Streak SET HighestStreak = $highestStreak WHERE UserId = $userId";
                    command.Parameters.AddWithValue("$userId", UserSession.Id);
                    command.Parameters.AddWithValue("$highestStreak", currentStreakFromDatabase);

                    command.ExecuteNonQuery();
                }
            }
        }
        else
        {
            // creates and sets the yesterday variable to yesterday's date in the correct format
            DateTime yesterday = DateTime.Now.AddDays(-1);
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
    }
}