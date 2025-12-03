using System;
using System.Collections.Generic;
using System.Linq;
using Avalonia.Controls;
using Avalonia.Interactivity;
using Microsoft.Data.Sqlite;
using AlgebraRevisionApp.Views;
using Views;
using AlgebraRevisionApp.ViewModels;
using LiveChartsCore;

namespace AlgebraRevisionApp.Views;

// Homescreen page which opens up when the user logins to their account

public partial class HomeScreenWindow : Window
{
    // variable initialisation
    public double totalFlashcardsProgressScore = 0;
    public double totalMCQProgressScore = 0;
    public int numberOfEasyFlashcards = 0;
    public int numberOfStillLearningFlashcards = 0;
    public int numberOfDontKnowFlashcards = 36;

    // array to store FlashcardId and score, retrieved from the UserFlashcard table
    public static long[,] flashcardAndScore = new long[36, 2];

    // public static long[,] flashcardAndScoreSorted = new long[36, 2];

    List<int> listOfFlashcardsId = new List<int>();

    public static Stack<long[]> StackOfFlashcards = new Stack<long[]>();

    static Stack<long[]> MergeSort(Stack<long[]> stack)
    {
        // stops the recusion if the stack has 1 or fewer elements 
        if (stack.Count <= 1)
        {
            return stack;
        }

        // each new stack stores half of the original stack
        Stack<long[]> s1 = new Stack<long[]>();
        Stack<long[]> s2 = new Stack<long[]>();

        // finds the number of items in half of the stack
        int half = stack.Count / 2;
        
        // pushes half of the stack into s1 and half into s2 in order to split the stack
        for (int i = 0; i < half; i++)
        {
            s1.Push(stack.Pop());
        }
        while (stack.Count > 0)
        {
            s2.Push(stack.Pop());
        }

        // recursion to split the elements in the stack so that each sub-stack has only 1 element
        s1 = MergeSort(s1);
        s2 = MergeSort(s2);

        //s1 = new Stack<long[]>(s1.Reverse());
        //s2 = new Stack<long[]>(s2.Reverse());

        List<long[]> tempList = new List<long[]>();
        while (s1.Count > 0 && s2.Count > 0)
        {
            if (s1.Peek()[1] <= s2.Peek()[1])
            {
                tempList.Add(s1.Pop());
            }
            else
            {
                tempList.Add(s2.Pop());
            }
        }

        // merges any remaining elements into the stack once the main comparision and merge has been completed
        while (s1.Count > 0)
        {
            tempList.Add(s1.Pop());
        }

        while (s2.Count > 0)
        {
            tempList.Add(s2.Pop());
        }

        // for loop to add the sorted items from the list into the stack starting with the flashcard with the highest score at the bottom to the lowest score at the top
        Stack<long[]> mergedStack = new Stack<long[]>();
        for (int i = tempList.Count - 1; i >= 0 ; i--)
        {
            mergedStack.Push(tempList[i]);
        }

        return mergedStack;
    }

    public HomeScreenWindow()
    {
        InitializeComponent();

        // updates the streak data in the database everytime the homescreen is opened
        Streak.StreakData();

        // prevents this window from being resized
        this.CanResize = false;

        DataContext = new ChartViewModel();

        // variable initialisation 
        NumOfQuestionsWindow.QuestionCount = 0;

        MultipleChoiceBase.questionNumberVar = 1;

        MultipleChoiceBase.numberOfCorrect = 0;

        // variables to link the elements from the .axaml file to .axaml.cs file
        var welcomeMessage = this.FindControl<TextBlock>("nameWelcomeMessage");
        var currentStreak = this.FindControl<TextBlock>("CurrentStreakNum");
        var highestStreak = this.FindControl<TextBlock>("HighestStreakNum");
        var confidentNum = this.FindControl<TextBlock>("ConfidentNum");
        var stillLearningNum = this.FindControl<TextBlock>("StillLearningNum");
        var dontKnowNum = this.FindControl<TextBlock>("DontKnowNum");
        var multipleChoiceQuestionProgressBar = this.FindControl<ProgressBar>("MultipleChoiceQuestionsProgressBar");
        var flashcardsProgressBar = this.FindControl<ProgressBar>("FlashcardsProgressBar");

        // creates the connection to the database
        string path = "./algebrarevisionapp.db";

        using var connection = new SqliteConnection($"Data Source={path}");

        connection.Open();

        var command = connection.CreateCommand();

        // retrieves the first name of the user that is currently logged into the app through the user's Id
        // sets the name on the home screen to the retieved name
        command.CommandText = "SELECT firstName FROM Users WHERE Id = $Id";
        command.Parameters.AddWithValue("$Id", UserSession.Id);
        welcomeMessage.Text = $"Welcome {(string)command.ExecuteScalar()}!";

        command.Parameters.Clear();

        // retrieves the current streak from the Streak table
        // sets the current streak on the homescreen to the retrieved value
        command.CommandText = "SELECT CurrentStreak FROM Streak WHERE UserId = $userId";
        command.Parameters.AddWithValue("$userId", UserSession.Id);
        currentStreak.Text = Convert.ToString(command.ExecuteScalar());

        command.Parameters.Clear();

        // retrieves the highest streak from the Streak table
        // sets the highest streak on the homescreen to the retrieved value
        command.CommandText = "SELECT HighestStreak FROM Streak WHERE UserId = $userId";
        command.Parameters.AddWithValue("$userId", UserSession.Id);
        highestStreak.Text = Convert.ToString(command.ExecuteScalar());

        command.Parameters.Clear();

        // adds the Id of each flashcard from the Flashcard table into a list
        command.CommandText = "SELECT COUNT(*) FROM Flashcard";
        long count = Convert.ToInt64(command.ExecuteScalar());

        command.Parameters.Clear();

        for (int i = 0; i < count; i++)
        {
            command.Parameters.Clear();

            // pushes id of flashcard onto the list
            command.CommandText = "SELECT Id FROM Flashcard WHERE Id = $Id";
            command.Parameters.AddWithValue("$Id", i + 1);
            object? result = command.ExecuteScalar();
            listOfFlashcardsId.Add(Convert.ToInt32(result));

            command.Parameters.Clear();
        }

        // inserts a new flashcard-user record into the UserFlashcard table and sets the 4 variables to 0 (if it doesn't already exist)
        using (var insertCommand = connection.CreateCommand())
        {
            insertCommand.Connection = connection;

            foreach (var flashcardId in listOfFlashcardsId)
            {
                insertCommand.Parameters.Clear();

                // checks if it already exists
                insertCommand.CommandText = "SELECT COUNT(*) FROM UserFlashcard WHERE UserId = $UserId AND FlashcardId = $FlashcardId";
                insertCommand.Parameters.AddWithValue("$UserId", UserSession.Id);
                insertCommand.Parameters.AddWithValue("$FlashcardId", flashcardId);

                var exists = (long)insertCommand.ExecuteScalar();

                // inserts only if it doesn't exist
                if (exists == 0)
                {
                    insertCommand.Parameters.Clear();

                    insertCommand.CommandText = "INSERT INTO UserFlashcard (UserId, FlashcardId, Score, Easy, Moderate, Difficult, ProgressScore) VALUES ($UserId, $FlashcardId, $Score, $Easy, $Moderate, $Difficult, $ProgressScore)";
                    insertCommand.Parameters.AddWithValue("$UserId", UserSession.Id);
                    insertCommand.Parameters.AddWithValue("$FlashcardId", flashcardId);
                    insertCommand.Parameters.AddWithValue("$Score", 0);
                    insertCommand.Parameters.AddWithValue("$Easy", 0);
                    insertCommand.Parameters.AddWithValue("$Moderate", 0);
                    insertCommand.Parameters.AddWithValue("$Difficult", 0);
                    insertCommand.Parameters.AddWithValue("$ProgressScore", 0);

                    insertCommand.ExecuteNonQuery();
                }
            }
        }

        command.Parameters.Clear();

        // adds the flashcard Id and score from the database into the 2D array one at a time
        command.CommandText = "SELECT FlashcardId, Score FROM UserFlashcard WHERE UserId = $UserId";
        command.Parameters.AddWithValue("$UserId", UserSession.Id);

        using (var reader = command.ExecuteReader())
        {
            int i = 0;
            while (reader.Read() && i < count)
            {
                flashcardAndScore[i, 0] = Convert.ToInt64(reader.GetInt64(0));
                flashcardAndScore[i, 1] = Convert.ToInt64(reader.GetInt64(1));
                i++;
            }
        }

        command.Parameters.Clear();

        // checks the number of times each flashcard has been categorised as easy and increases the count in the 'confident' category
        if (count > 0)
        {
            command.CommandText = "SELECT Easy FROM UserFlashcard WHERE UserId = $UserId";
            command.Parameters.AddWithValue("$UserId", UserSession.Id);

            using (var reader = command.ExecuteReader())
            {
                while (reader.Read())
                {
                    if (reader.GetInt64(0) >= 10)
                    {
                        numberOfEasyFlashcards++;
                    }
                }
            }

            command.Parameters.Clear();

            // checks if the flashcard has a score of atleast 1 and increases the number of flashcards in the 'still learning category'
            command.CommandText = "SELECT Score FROM UserFlashcard WHERE UserId = $UserId";
            command.Parameters.AddWithValue("$UserId", UserSession.Id);

            using (var reader = command.ExecuteReader())
            {
                while (reader.Read())
                {
                    if (reader.GetInt64(0) >= 1)
                    {
                        numberOfStillLearningFlashcards++;
                    }
                }
            }
        }

        // equation to calculate the number of flashcards in the 'don't know' category
        numberOfDontKnowFlashcards = numberOfDontKnowFlashcards - numberOfEasyFlashcards - numberOfStillLearningFlashcards;

        confidentNum.Text = numberOfEasyFlashcards.ToString();
        stillLearningNum.Text = numberOfStillLearningFlashcards.ToString();
        dontKnowNum.Text = numberOfDontKnowFlashcards.ToString();

        command.Parameters.Clear();

        totalFlashcardsProgressScore = 0;
        totalMCQProgressScore = 0;

        // calculates progress for the MCQ section and displays it through the progress bar
        command.CommandText = "SELECT EMA_Latest FROM UserMultipleChoiceQuizProgress WHERE UserId = $UserId";
        command.Parameters.AddWithValue("$UserId", UserSession.Id);

        int countMCQ = 0;

        using (var reader = command.ExecuteReader())
        {
            // adds together all the Latest EMAs for the user in the UserMultipleChoiceQuizProgress table
            while (reader.Read())
            {
                totalMCQProgressScore += Convert.ToDouble(reader.GetValue(0));
                countMCQ++;
            }
        }

        // equation to calculate overall MCQ progress score
        totalMCQProgressScore = totalMCQProgressScore / countMCQ;

        // assigns the MCQ progress score value to the MCQ progress bar
        multipleChoiceQuestionProgressBar.Value = totalMCQProgressScore;

        command.Parameters.Clear();
        
        // calculates progress for the flashcards section and displays it through the progress bar 
        command.CommandText = "SELECT ProgressScore FROM UserFlashcard WHERE UserId = $UserId";
        command.Parameters.AddWithValue("$UserId", UserSession.Id);

        int countFlashcards = 0;

        using (var reader = command.ExecuteReader())
        {
            // adds together the progress score of all the flashcards for the user in the UserFlashcard table
            while (reader.Read() && countFlashcards < count)
            {
                totalFlashcardsProgressScore += Convert.ToDouble(reader.GetValue(0));
                countFlashcards++;
            }
        }

        // equation to calculate overall flashcard progress score
        totalFlashcardsProgressScore = (totalFlashcardsProgressScore / countFlashcards) * 100;

        // assigns the flashcard progress score value to the flashcard progress bar
        flashcardsProgressBar.Value = totalFlashcardsProgressScore;


        // clears the stack of flashcards before adding the flashcards again when the homescreen is reopened
        StackOfFlashcards.Clear();

        // populates the stack with the flashCardAndScore arrays
        for (int i = 0; i < flashcardAndScore.GetLength(0); i++)
        {
            long[] pair = new long[] { flashcardAndScore[i, 0], flashcardAndScore[i, 1] };
            StackOfFlashcards.Push(pair);
        }

        // applies merge sort to the stack of flashcards to place the flashcard with the highest score at the bottom and the flashcard with the lowest score at the top of the stack
        StackOfFlashcards = MergeSort(StackOfFlashcards);

        Console.WriteLine($"StackOfFlashcards count: {StackOfFlashcards.Count}");
    }

    private void LogoutClick(object? sender, RoutedEventArgs e)
    {
        // opens the login page when the user clicks the logout button

        UserSession.Id = 0;

        var window = new MainWindow();
        window.Show();
        this.Close();
    }

    private void AlgebraClick(object? sender, RoutedEventArgs e)
    {
        // opens the algebra homescreen when the button is clicked and closes the homescreen
        var window = new AlgebraHomeScreen();
        window.Show();
        this.Close();
    }

    private void FlashcardsClick(object? sender, RoutedEventArgs e)
    {
        // opens the flashcards when the button is clicked and closes the homescreen
        var window = new FlashcardsWindow();
        window.Show();
        this.Close();
    }
}