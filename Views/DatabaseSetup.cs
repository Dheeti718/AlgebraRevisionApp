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
                CREATE TABLE IF NOT EXISTS Flashcard (
                    Id INTEGER PRIMARY KEY AUTOINCREMENT,
                    FlashcardQuestion TEXT UNIQUE,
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
                    FOREIGN KEY (FlashcardId) REFERENCES Flashcard(Id),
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
                    Counter INT,
                    Percentage DOUBLE,
                    FOREIGN KEY (UserId) REFERENCES Users(Id),
                    PRIMARY KEY (UserId, Topic)
                );
            ";
            command.ExecuteNonQuery();

            // creates a new table to store the user's algebra multiple choice questions accuracy each day if it doesn't already exist
            command.CommandText =
            @"
                CREATE TABLE IF NOT EXISTS UserMultipleChoiceQuizAccuracyPerDay (
                    UserId INTEGER NOT NULL,
                    Date TEXT NOT NULL,
                    NumOfQuestionsCorrect INTEGER,
                    NumOfQuestions INTEGER,
                    FOREIGN KEY (UserId) REFERENCES Users(Id),
                    PRIMARY KEY (UserId, Date)
                );
            ";
            command.ExecuteNonQuery();

            // creates a new table to store the user's data for current and highest streak if it doesn't already exist
            command.CommandText =
            @"
                CREATE TABLE IF NOT EXISTS Streak (
                    UserId INTEGER NOT NULL,
                    CurrentStreak INTEGER,
                    HighestStreak INTEGER,
                    LastActiveDate TEXT NOT NULL,
                    FOREIGN KEY (UserId) REFERENCES Users(Id),
                    PRIMARY KEY (UserId)
                );
            ";
            command.ExecuteNonQuery();

            // inserts the flashcard questions and flashcard answers into the Flashcard table
            command.CommandText =
            @"
                INSERT OR IGNORE INTO Flashcard (FlashcardQuestion, FlashcardAnswer)
                VALUES 
                    ('Equation of the area of a circle', 'Formulas/AreaOfCircle.png'),
                    ('Equation of the area of a parallelogram', 'Formulas/AreaOfParallelogram.png'),
                    ('Equation of the area of a right-angle triangle', 'Formulas/AreaOfRightAngleTriangle.png'),
                    ('Equation of the area of a sector', 'Formulas/AreaOfSector.png'),
                    ('Equation of the area of a semi-circle', 'Formulas/AreaOfSemiCircle.png'),
                    ('Equation of the area of a trapezium', 'Formulas/AreaOfTrapezium.png'),
                    ('Equation of the area of a triangle', 'Formulas/AreaOfTriangle.png'),
                    ('Equation of the circumference of a circle', 'Formulas/CircumferenceOfCircle.png'),
                    ('Equation for compound interest', 'Formulas/CompoundInterest.png'),
                    ('Cos(x)', 'Formulas/Cos.png'),
                    ('Cosine rule for finding an angle', 'Formulas/CosineRuleForAngle.png'),
                    ('Cosine rule for finding a length', 'Formulas/CosineRuleForLength.png'),
                    ('Equation for density', 'Formulas/Density.png'),
                    ('Equation for depreciation', 'Formulas/Depreciation.png'),
                    ('Equation to find the exterior angle of a regular polygon', 'Formulas/ExteriorAngleOfRegularPolygon.png'),
                    ('Equation for frequency density', 'Formulas/FrequencyDensity.png'),
                    ('Equation for inverse proportionality', 'Formulas/InverseProportionality.png'),
                    ('Equation for percentage change', 'Formulas/PercentageChange.png'),
                    ('Equation to calculate the percentage of an amount', 'Formulas/PercentageOfAnAmount.png'),
                    ('Equation for the perimeter of a sector', 'Formulas/PerimeterOfSector.png'),
                    ('Equation for the perimeter of a semi-circle', 'Formulas/PerimeterOfSemiCircle.png'),
                    ('Equation for pressure', 'Formulas/Pressure.png'),
                    ('Probability “and” rule', 'Formulas/ProbabilityAndRule.png'),
                    ('Probability “or” rule', 'Formulas/ProbabilityOrRule.png'),
                    ('Equation for proportionality', 'Formulas/Proportionality.png'),
                    ('Pythagoras theorem', 'Formulas/PythagorasTheorem.png'),
                    ('Quadratic equation', 'Formulas/QuadraticEquation.png'),
                    ('Sin(x)', 'Formulas/Sin.png'),
                    ('Sine rule', 'Formulas/SineRule.png'),
                    ('Equation for speed', 'Formulas/Speed.png'),
                    ('Equation for sum of interior angles in a polygon', 'Formulas/SumOfInteriorAnglesOfRegularPolygon.png'),
                    ('Tan(x)', 'Formulas/Tan.png'),
                    ('Equation for the volume of a cuboid', 'Formulas/VolumeOfCuboid.png'),
                    ('Equation for the volume of a cylinder', 'Formulas/VolumeOfCylinder.png'),
                    ('Equation for the volume of a prism', 'Formulas/VolumeOfPrism.png'),
                    ('Equation for the volume of a pyramid', 'Formulas/VolumeOfPyramid.png')
            ";
            command.ExecuteNonQuery();

        }

        Console.WriteLine("Database ready");
    }
}