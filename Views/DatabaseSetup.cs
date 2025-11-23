using Microsoft.Data.Sqlite;
using System;
using System.IO;

class DatabaseSetup
{
    public static void Initialize()
    {
        // path to the database store in bin/Debug/net9.0
        string path = "./algebrarevisionapp.db";

        using var connection = new SqliteConnection($"Data Source={path}");
        {
            connection.Open();

            // creates a new table with 5 fields to store the users's details if it doesn't already exist 
            var command = connection.CreateCommand();
            command.CommandText =
            @"
                CREATE TABLE IF NOT EXISTS Users (
                    Id INTEGER PRIMARY KEY AUTOINCREMENT,
                    FirstName TEXT,
                    LastName TEXT,
                    Username TEXT NOT NULL UNIQUE,
                    Password TEXT NOT NULL,
                    UniqueSalt TEXT NOT NULL
                );
            ";
            command.ExecuteNonQuery();

            // creates a new table with 3 fields to store flashcards if it doesn't already exist 
            command.CommandText =
            @"
                CREATE TABLE IF NOT EXISTS Flashcards (
                    Id INTEGER PRIMARY KEY AUTOINCREMENT,
                    FlashcardQuestion TEXT,
                    FlashcardAnswer TEXT
                );
            ";
            command.ExecuteNonQuery();

            // creates a new table with these fields to store flashcards-user relationship if it doesn't already exist 
            command.CommandText =
            @"
                CREATE TABLE IF NOT EXISTS UserFlashcard (
                    UserId INTEGER NOT NULL,
                    FlashcardId INTEGER NOT NULL,
                    Score INTEGER,
                    Easy INTEGER,
                    Moderate INTEGER,
                    Difficult INTEGER,
                    ProgressScore FLOAT,
                    FOREIGN KEY (UserId) REFERENCES Users(Id),
                    FOREIGN KEY (FlashcardId) REFERENCES Flashcards(Id),
                    PRIMARY KEY (UserId, FlashcardId)
                );
            ";
            command.ExecuteNonQuery();

            // creates a new table with these fields to store the user's progress for the multiple choice quiz if it doesn't already exist 
            command.CommandText =
            @"
                CREATE TABLE IF NOT EXISTS UserMultipleChoiceQuizProgress (
                    UserId INTEGER NOT NULL,
                    Topic TEXT,
                    EMA_Latest DOUBLE,
                    EMA_Previous DOUBLE,
                    Date TEXT NOT NULL,
                    Percentage DOUBLE,
                    Counter INT,
                    FOREIGN KEY (UserId) REFERENCES Users(Id),
                    PRIMARY KEY (UserId, Topic)
                );
            ";
            command.ExecuteNonQuery();
        }

        Console.WriteLine("Database ready");
    }
}