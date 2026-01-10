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

// -----------------------------------------------------------------------------------------------
// Class Name: HomeScreenWindow
// Inherits: Window
// Description: This class represents the home screen window of the application. It displays user information such
//              as their name, current streak, highest streak, and flashcard proficiency. It also provides
//              navigation to the algebra home screen and flashcards sections.
// -----------------------------------------------------------------------------------------------

public partial class HomeScreenWindow : Window
{
    // Variable initialisation
    public double totalFlashcardsProgressScore = 0;
    public double totalMCQProgressScore = 0;
    public int numberOfEasyFlashcards = 0;
    public int numberOfStillLearningFlashcards = 0;
    public int numberOfDontKnowFlashcards = 36;

    // Array to store FlashcardId and score, retrieved from the UserFlashcard table
    public static long[,] flashcardAndScore = new long[36, 2];

    // List to store the Ids of all flashcards in the Flashcard table
    public List<int> listOfFlashcardsId = new List<int>();

    // Stack to store FlashcardId and score pairs after sorting has been completed using merge sort
    public static Stack<long[]> StackOfFlashcards = new Stack<long[]>();

    // -----------------------------------------------------------------------------------------------
    // Function Name: MergeSort
    // Returns: Stack<long[]>
    // Description: This function implements the merge sort algorithm to sort a stack of long arrays.
    //              Each long array contains two elements: FlashcardId and Score. The function sorts the stack based on the Score with
    //              the highest score at the bottom and the lowest score at the top.
    //              It recursively divides the stack into smaller stacks, sorts them, and then merges them back together in sorted order.
    // -----------------------------------------------------------------------------------------------
    static Stack<long[]> MergeSort(Stack<long[]> stack)
    {
        // Stops the recusion if the stack has 1 or fewer elements 
        if (stack.Count <= 1)
        {
            return stack;
        }

        // Each new stack stores half of the original stack
        Stack<long[]> s1 = new Stack<long[]>();
        Stack<long[]> s2 = new Stack<long[]>();

        // Finds the number of items in half of the stack
        int half = stack.Count / 2;
        
        // Pushes half of the stack into s1 and half into s2 in order to split the stack
        for (int i = 0; i < half; i++)
        {
            s1.Push(stack.Pop());
        }

        while (stack.Count > 0)
        {
            s2.Push(stack.Pop());
        }

        // Recursion to split the elements in the stack so that each sub-stack has only 1 element
        s1 = MergeSort(s1);
        s2 = MergeSort(s2);

        // Merges the 2 stacks back together in sorted order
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

        // Merges any remaining elements into the stack once the main comparision and merge has been completed
        while (s1.Count > 0)
        {
            tempList.Add(s1.Pop());
        }

        while (s2.Count > 0)
        {
            tempList.Add(s2.Pop());
        }

        // For loop to add the sorted items from the list into the stack starting with the flashcard with the highest score at the bottom to the lowest score at the top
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

        // Updates the streak data in the database everytime the homescreen is opened
        Streak.StreakData();

        // Prevents this window from being resized
        this.CanResize = false;

        DataContext = new ChartViewModel();

        // Variable initialisation 
        NumOfQuestionsWindow.QuestionCount = 0;

        MultipleChoiceBase.questionNumberVar = 1;

        MultipleChoiceBase.numberOfCorrect = 0;

        // Variables to link the elements from the .axaml file to .axaml.cs file
        var welcomeMessage = this.FindControl<TextBlock>("nameWelcomeMessage");
        var currentStreak = this.FindControl<TextBlock>("CurrentStreakNum");
        var highestStreak = this.FindControl<TextBlock>("HighestStreakNum");
        var confidentNum = this.FindControl<TextBlock>("ConfidentNum");
        var stillLearningNum = this.FindControl<TextBlock>("StillLearningNum");
        var dontKnowNum = this.FindControl<TextBlock>("DontKnowNum");
        var multipleChoiceQuestionProgressBar = this.FindControl<ProgressBar>("MultipleChoiceQuestionsProgressBar");
        var flashcardsProgressBar = this.FindControl<ProgressBar>("FlashcardsProgressBar");

        // Creates the connection to the database
        string path = "./algebrarevisionapp.db";

        using var connection = new SqliteConnection($"Data Source={path}");

        connection.Open();

        var command = connection.CreateCommand();

        // Retrieves the first name of the user that is currently logged into the app through the user's Id
        // Sets the name on the home screen to the retieved name
        command.CommandText = "SELECT firstName FROM Users WHERE Id = $Id";
        command.Parameters.AddWithValue("$Id", UserSession.Id);
        welcomeMessage.Text = $"Welcome {(string)command.ExecuteScalar()}!";

        command.Parameters.Clear();

        // Retrieves the current streak from the Streak table
        // Sets the current streak on the homescreen to the retrieved value
        command.CommandText = "SELECT CurrentStreak FROM Streak WHERE UserId = $userId";
        command.Parameters.AddWithValue("$userId", UserSession.Id);
        currentStreak.Text = Convert.ToString(command.ExecuteScalar());

        command.Parameters.Clear();

        // Retrieves the highest streak from the Streak table
        // Sets the highest streak on the homescreen to the retrieved value
        command.CommandText = "SELECT HighestStreak FROM Streak WHERE UserId = $userId";
        command.Parameters.AddWithValue("$userId", UserSession.Id);
        highestStreak.Text = Convert.ToString(command.ExecuteScalar());

        command.Parameters.Clear();

        // Adds the Id of each flashcard from the Flashcard table into a list
        command.CommandText = "SELECT COUNT(*) FROM Flashcard";
        long count = Convert.ToInt64(command.ExecuteScalar());

        command.Parameters.Clear();

        for (int i = 0; i < count; i++)
        {
            command.Parameters.Clear();

            // Pushes id of flashcard onto the list
            command.CommandText = "SELECT Id FROM Flashcard WHERE Id = $Id";
            command.Parameters.AddWithValue("$Id", i + 1);
            object? result = command.ExecuteScalar();
            listOfFlashcardsId.Add(Convert.ToInt32(result));

            command.Parameters.Clear();
        }

        // Inserts a new flashcard-user record into the UserFlashcard table and sets the 4 variables to 0 (if it doesn't already exist)
        using (var insertCommand = connection.CreateCommand())
        {
            insertCommand.Connection = connection;

            foreach (var flashcardId in listOfFlashcardsId)
            {
                insertCommand.Parameters.Clear();

                // Checks if it already exists
                insertCommand.CommandText = "SELECT COUNT(*) FROM UserFlashcard WHERE UserId = $UserId AND FlashcardId = $FlashcardId";
                insertCommand.Parameters.AddWithValue("$UserId", UserSession.Id);
                insertCommand.Parameters.AddWithValue("$FlashcardId", flashcardId);

                var exists = (long)insertCommand.ExecuteScalar();

                // Inserts only if it doesn't exist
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

        // Adds the flashcard Id and score from the database into the 2D array one at a time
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

        // Checks the number of times each flashcard has been categorised as easy and increases the count in the 'confident' category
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

            // Checks if the flashcard has a score of at least 1 and increases the number of flashcards in the 'still learning category'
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

        // Equation to calculate the number of flashcards in the 'don't know' category
        numberOfDontKnowFlashcards = numberOfDontKnowFlashcards - numberOfEasyFlashcards - numberOfStillLearningFlashcards;

        confidentNum.Text = numberOfEasyFlashcards.ToString();
        stillLearningNum.Text = numberOfStillLearningFlashcards.ToString();
        dontKnowNum.Text = numberOfDontKnowFlashcards.ToString();

        command.Parameters.Clear();

        totalFlashcardsProgressScore = 0;
        totalMCQProgressScore = 0;

        // Calculates progress for the MCQ section and displays it through the progress bar
        command.CommandText = "SELECT EMA_Latest FROM UserMultipleChoiceQuizProgress WHERE UserId = $UserId";
        command.Parameters.AddWithValue("$UserId", UserSession.Id);

        int countMCQ = 0;

        using (var reader = command.ExecuteReader())
        {
            // Adds together all the Latest EMAs for the user in the UserMultipleChoiceQuizProgress table
            while (reader.Read())
            {
                totalMCQProgressScore += Convert.ToDouble(reader.GetValue(0));
                countMCQ++;
            }
        }

        // Equation to calculate overall MCQ progress score
        totalMCQProgressScore = totalMCQProgressScore / countMCQ;

        // Assigns the MCQ progress score value to the MCQ progress bar
        multipleChoiceQuestionProgressBar.Value = totalMCQProgressScore;

        command.Parameters.Clear();
        
        // Calculates progress for the flashcards section and displays it through the progress bar 
        command.CommandText = "SELECT ProgressScore FROM UserFlashcard WHERE UserId = $UserId";
        command.Parameters.AddWithValue("$UserId", UserSession.Id);

        int countFlashcards = 0;

        using (var reader = command.ExecuteReader())
        {
            // Adds together the progress score of all the flashcards for the user in the UserFlashcard table
            while (reader.Read() && countFlashcards < count)
            {
                totalFlashcardsProgressScore += Convert.ToDouble(reader.GetValue(0));
                countFlashcards++;
            }
        }

        // Equation to calculate overall flashcard progress score
        totalFlashcardsProgressScore = (totalFlashcardsProgressScore / countFlashcards) * 100;

        // Assigns the flashcard progress score value to the flashcard progress bar
        flashcardsProgressBar.Value = totalFlashcardsProgressScore;


        // Clears the stack of flashcards before adding the flashcards again when the homescreen is reopened
        StackOfFlashcards.Clear();

        // Populates the stack with the flashCardAndScore arrays
        for (int i = 0; i < flashcardAndScore.GetLength(0); i++)
        {
            long[] pair = new long[] { flashcardAndScore[i, 0], flashcardAndScore[i, 1] };
            StackOfFlashcards.Push(pair);
        }

        // Applies merge sort to the stack of flashcards to place the flashcard with the highest score at the bottom and the flashcard with the lowest score at the top of the stack
        StackOfFlashcards = MergeSort(StackOfFlashcards);
    }

    // Opens the login page when the user clicks the logout button
    private void LogoutClick(object? sender, RoutedEventArgs e)
    {
        UserSession.Id = 0;

        var window = new MainWindow();
        window.Show();
        this.Close();
    }

    // Opens the algebra homescreen when the button is clicked and closes the homescreen
    private void AlgebraClick(object? sender, RoutedEventArgs e)
    {
        var window = new AlgebraHomeScreen();
        window.Show();
        this.Close();
    }

    // Opens the flashcards when the button is clicked and closes the homescreen
    private void FlashcardsClick(object? sender, RoutedEventArgs e)
    {
        var window = new FlashcardsWindow();
        window.Show();
        this.Close();
    }
}