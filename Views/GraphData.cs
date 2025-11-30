using System;
using System.Collections.Generic;
using System.Linq;
using Avalonia.Controls;
using Avalonia.Interactivity;
using Microsoft.Data.Sqlite;
using System.IO;
using static Microsoft.EntityFrameworkCore.DbLoggerCategory.Database;
using System.Security.Cryptography.X509Certificates;

namespace AlgebraRevisionApp
{
    // class to store the date and percentage as objects
    public class GraphEntry
    {
        public DateTime Date { get; set; }
        public double AccuracyPercentage { get; set; }
    }

    public class GraphData
    {
        // function to get the list of date and percentage objects
        public List<GraphEntry> GetGraphData()
        {
            // creates a new list of objects composed of the date and percentage
            var dataFromDatabase = new List<GraphEntry>();

            // establishes connection to the database
            string path = "./algebrarevisionapp.db";

            using var connection = new SqliteConnection($"Data Source={path}");

            connection.Open();

            var command = connection.CreateCommand();

            // checks if a record for the user exists in the UserMultipleChoiceQuizAccuracyPerDay table
            command.CommandText = "SELECT exists(SELECT 1 FROM UserMultipleChoiceQuizAccuracyPerDay WHERE UserId = $userId) AS record_exists";
            command.Parameters.AddWithValue("$userId", UserSession.Id);

            long record_exists = (long)command.ExecuteScalar();

            command.Parameters.Clear();

            // reads the data in the database if atleast one record for the user exists
            if (record_exists == 1)
            {
                command.CommandText = "SELECT Date, NumOfQuestionsCorrect, NumOfQuestions FROM UserMultipleChoiceQuizAccuracyPerDay WHERE UserId = $userId";
                command.Parameters.AddWithValue("$userId", UserSession.Id);

                using var reader = command.ExecuteReader();

                while (reader.Read())
                {
                    // creates a new GraphEntry object consisting of the date and corresponding percentage from the database
                    // adds this object to the new list of objects created
                    dataFromDatabase.Add(new GraphEntry
                    {
                        Date = DateTime.Parse(reader.GetString(0)).Date,
                        AccuracyPercentage = Math.Round((double)reader.GetInt32(1) / (double)reader.GetInt32(2) * 100, 1)
                    });
                }

                command.Parameters.Clear();
            }
            // creates a new GraphEntry object and assigns it the current date and percentage of 0 if a record doesn't exist for the user in the UserMultipleChoiceQuizAccuracyPerDay table
            else
            {
                dataFromDatabase.Add(new GraphEntry{Date = DateTime.Now, AccuracyPercentage = 0});
            }

            // returns the list of GraphEntry objects
            return dataFromDatabase;
        }
    }
}


