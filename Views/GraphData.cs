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
    public class GraphEntry
    {
        public DateTime Date { get; set; }
        public double AccuracyPercentage { get; set; }
    }

    public class GraphData
    {
        public List<GraphEntry> GetGraphData()
        {
            var dataFromDatabase = new List<GraphEntry>();

            string path = "./algebrarevisionapp.db";

            using var connection = new SqliteConnection($"Data Source={path}");

            connection.Open();

            var command = connection.CreateCommand();

            command.CommandText = "SELECT exists(SELECT 1 FROM UserMultipleChoiceQuizAccuracyPerDay WHERE UserId = $userId) AS record_exists";
            command.Parameters.AddWithValue("$userId", UserSession.Id);

            long record_exists = (long)command.ExecuteScalar();

            command.Parameters.Clear();

            if (record_exists == 1)
            {
                command.CommandText = "SELECT Date, NumOfQuestionsCorrect, NumOfQuestions FROM UserMultipleChoiceQuizAccuracyPerDay WHERE UserId = $userId";
                command.Parameters.AddWithValue("$userId", UserSession.Id);

                using var reader = command.ExecuteReader();

                while (reader.Read())
                {
                    dataFromDatabase.Add(new GraphEntry
                    {
                        Date = DateTime.Parse(reader.GetString(0)).Date,
                        AccuracyPercentage = (double)reader.GetInt32(1) / (double)reader.GetInt32(2) * 100
                    });
                }

                command.Parameters.Clear();
            }
            else
            {
                dataFromDatabase.Add(new GraphEntry{Date = DateTime.Now, AccuracyPercentage = 0});
            }

            Console.WriteLine("Data from database: " + dataFromDatabase);

            return dataFromDatabase;
        }
    }
}


