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

    // -----------------------------------------------------------------------------------------------
    // Class Name: GraphEntry
    // Description: This class represents a single entry in the graph data, consisting of a date and an accuracy percentage.
    //              It creates objects that hold the date and corresponding percentage values retrieved from the database.
    // -----------------------------------------------------------------------------------------------
    public class GraphEntry
    {
        public DateTime Date { get; set; }
        public double AccuracyPercentage { get; set; }
    }

    // -----------------------------------------------------------------------------------------------
    // Class Name: GraphData
    // Description: This class is responsible for retrieving graph data from the database.
    //              It contains a method to get a list of GraphEntry objects, each representing a date and its corresponding accuracy percentage.
    // -----------------------------------------------------------------------------------------------
    public class GraphData
    {

        // -----------------------------------------------------------------------------------------------
        // Function Name: GetGraphData
        // Returns: List<GraphEntry>
        // Description: This function retrieves graph data from the database.
        //              It checks if records exist for the current user in the UserMultipleChoiceQuizAccuracyPerDay table.
        //              If records exist, it retrieves the date and accuracy percentage for each record.
        //              If no records exist, it creates a default entry with the current date and an accuracy percentage of 0.
        //              The function returns a list of GraphEntry objects containing the date and accuracy percentage.
        // -----------------------------------------------------------------------------------------------

        public List<GraphEntry> GetGraphData()
        {
            // Creates a new list of objects composed of the date and percentage
            var dataFromDatabase = new List<GraphEntry>();

            // Establishes connection to the database
            string path = "./algebrarevisionapp.db";

            using var connection = new SqliteConnection($"Data Source={path}");

            connection.Open();

            var command = connection.CreateCommand();

            // Checks if a record for the user exists in the UserMultipleChoiceQuizAccuracyPerDay table
            command.CommandText = "SELECT exists(SELECT 1 FROM UserMultipleChoiceQuizAccuracyPerDay WHERE UserId = $userId) AS record_exists";
            command.Parameters.AddWithValue("$userId", UserSession.Id);

            long record_exists = (long)command.ExecuteScalar();

            command.Parameters.Clear();

            // Reads the data in the database if atleast one record for the user exists
            if (record_exists == 1)
            {
                command.CommandText = "SELECT Date, NumOfQuestionsCorrect, NumOfQuestions FROM UserMultipleChoiceQuizAccuracyPerDay WHERE UserId = $userId";
                command.Parameters.AddWithValue("$userId", UserSession.Id);

                using var reader = command.ExecuteReader();

                while (reader.Read())
                {
                    // Creates a new GraphEntry object consisting of the date and corresponding percentage from the database
                    // Adds this object to the new list of objects created
                    dataFromDatabase.Add(new GraphEntry
                    {
                        Date = DateTime.Parse(reader.GetString(0)).Date,
                        AccuracyPercentage = Math.Round((double)reader.GetInt32(1) / (double)reader.GetInt32(2) * 100, 1)
                    });
                }

                command.Parameters.Clear();
            }
            // Creates a new GraphEntry object and assigns it the current date and percentage of 0 if a record doesn't exist for the user in the UserMultipleChoiceQuizAccuracyPerDay table
            else
            {
                dataFromDatabase.Add(new GraphEntry{Date = DateTime.Now, AccuracyPercentage = 0});
            }

            // Returns the list of GraphEntry objects
            return dataFromDatabase;
        }
    }
}


