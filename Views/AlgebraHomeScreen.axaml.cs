using System;
using System.Collections.Generic;
using Avalonia.Controls;
using Avalonia.Interactivity;
using Microsoft.Data.Sqlite;
using AlgebraRevisionApp.Views;
using Views;
using AppForMathsRevision.Views;

namespace AlgebraRevisionApp.Views;

// -----------------------------------------------------------------------------------------------
// Class Name: AlgebraHomeScreen
// Inherits: Window
// Description: This class represents the algebra home screen window in the application. It provides
//              access to the various algebra topic quizzes. The window displays 8 topics, each represented by a button
//              that opens the corresponding multiple choice quiz when clicked. Additionally, the window shows
//              proficiency progress bars for each topic based on the user's performance in previous quizzes.
// -----------------------------------------------------------------------------------------------

public partial class AlgebraHomeScreen : Window
{
    // List of topics for multiple choice quiz section
    List<string> topics = new List<string>();

    public AlgebraHomeScreen()
    {
        InitializeComponent();

        // Prevents this window from being resized
        this.CanResize = false;

        // Variable initialisation
        NumOfQuestionsWindow.QuestionCount = 0;

        MultipleChoiceBase.questionNumberVar = 1;

        MultipleChoiceBase.numberOfCorrect = 0;

        // List operation to add the 8 topic names to the list of topics
        topics.Add("Linear Equation");
        topics.Add("Quadratic Equation");
        topics.Add("Expanding Double Brackets");
        topics.Add("Expanding Single Bracket");
        topics.Add("Factorise into Single Bracket");
        topics.Add("Linear Simultaneous Equations");
        topics.Add("Collecting Like Terms");
        topics.Add("Rearrange the Equation");

        // Establises connection to the database 
        string path = "./algebrarevisionapp.db";

        using var connection = new SqliteConnection($"Data Source={path}");

        connection.Open();

        var command = connection.CreateCommand();

        // Checks if a record for each topic for each user exists
        foreach (var topic in topics)
        {
            command.CommandText = "SELECT exists(SELECT 1 FROM UserMultipleChoiceQuizProgress WHERE UserId = $userId AND Topic = $topic) AS record_exists";
            command.Parameters.AddWithValue("$userId", UserSession.Id);
            command.Parameters.AddWithValue("$topic", topic);

            long record_exists = (long)command.ExecuteScalar();

            if (record_exists == 1)
            {
                // Assigns the value in the EMA_Latest field to the proficiency progress bar for each topic

                command.CommandText = "SELECT EMA_Latest FROM UserMultipleChoiceQuizProgress WHERE UserId = $userId AND Topic = $topic";

                if (topic == "Linear Equation")
                {
                    LinearEquationsProficiency.Value = (double)command.ExecuteScalar();
                }
                else if (topic == "Quadratic Equation")
                {
                    QuadraticEquationsProficiency.Value = (double)command.ExecuteScalar();
                }
                else if (topic == "Expanding Double Brackets")
                {
                    ExpDoubleBracketsProficiency.Value = (double)command.ExecuteScalar();
                }
                else if (topic == "Expanding Single Bracket")
                {
                    ExpSingleBracketProficiency.Value = (double)command.ExecuteScalar();
                }
                else if (topic == "Factorise into Single Bracket")
                {
                    FactIntoSingleBracketProficiency.Value = (double)command.ExecuteScalar();
                }
                else if (topic == "Linear Simultaneous Equations")
                {
                    LinearSimultaneousEqProficiency.Value = (double)command.ExecuteScalar();
                }
                else if (topic == "Collecting Like Terms")
                {
                    CollectingLikeTermsProficiency.Value = (double)command.ExecuteScalar();
                }
                else if (topic == "Rearrange the Equation")
                {
                    RearrangeTheEquationProficiency.Value = (double)command.ExecuteScalar();
                }
            }
            else
            {
                // Assigns '0' to the proficiency progress bar if the topic record doesn't exist

                if (topic == "Linear Equation")
                {
                    LinearEquationsProficiency.Value = 0;
                }
                else if (topic == "Quadratic Equation")
                {
                    QuadraticEquationsProficiency.Value = 0;
                }
                else if (topic == "Quadratic Equation")
                {
                    ExpDoubleBracketsProficiency.Value = 0;
                }
                else if (topic == "Expanding Single Bracket")
                {
                    ExpSingleBracketProficiency.Value = 0;
                }
                else if (topic == "Factorise into Single Bracket")
                {
                    FactIntoSingleBracketProficiency.Value = 0;
                }
                else if (topic == "Linear Simultaneous Equations")
                {
                    LinearSimultaneousEqProficiency.Value = 0;
                }
                else if (topic == "Collecting Like Terms")
                {
                    CollectingLikeTermsProficiency.Value = 0;
                }
                else if (topic == "Rearrange the Equation")
                {
                    RearrangeTheEquationProficiency.Value = 0;
                }
            }

            command.Parameters.Clear();
        }
    }

    // Returns back to the home screen when the home button is clicked
    private void HomeButtonClick(object? sender, RoutedEventArgs e)
    {
        var window = new HomeScreenWindow();
        window.Show();
        this.Close();
    }

    // Logout button
    private void LogoutClick(object? sender, RoutedEventArgs e)
    {
        // Resets the value in the variable that stores the Id of the current user logged in
        UserSession.Id = 0;

        // Opens the login page
        var window = new MainWindow();
        window.Show();
        this.Close();
    }

    // -----------------------------------------------------------------------------------------------
    // Function Name: OpenPopUp
    // Inputs: Window nameOfWindow - the multiple choice quiz window to be opened
    // Description: This function displays a pop-up window that prompts the user to enter the number of questions
    //              they would like to answer for a specific algebra topic. If the user provides a valid integer input,
    //              the corresponding multiple choice quiz window is opened, and the algebra home screen is closed. If the user does not provide a valid input,
    //              an "invalid input" message is displayed.
    // -----------------------------------------------------------------------------------------------
    private async void OpenPopUp(Window nameOfWindow)
    {
        // Shows the pop-up to enter the number of questions the user would like to answer

        var numQuestionsWindow = new NumOfQuestionsWindow();

        // Requires an interger input to be valid
        int? numQuestions = await numQuestionsWindow.ShowDialog<int?>(this);
        
        if (numQuestions.HasValue)
        {
            // Opens the 'NameOfWindow' multiple choice screen when the button is clicked and the text block has a valid value
            // Closes the algebra homescreen
            
            nameOfWindow.Show();
            this.Close();
        }
        else
        {
            // Otherwise continues to display the algebra homescreen and the pop-up

            var homeWindow = new AlgebraHomeScreen();
            homeWindow.Show();
            this.Close();
        }
    }

    // Displays the pop-up to allow the user to enter the number of questions they would like to answer for a topic
    // Proceeds to open the respective multiple choice quiz screen

    private async void LinearEqMultipleChoiceClick(object? sender, RoutedEventArgs e)
    {
        OpenPopUp(new LinearEqMultipleChoice());
    }

    private async void QuadraticEqMultipleChoiceClick(object? sender, RoutedEventArgs e)
    {
        OpenPopUp(new QuadraticEqMultipleChoice());
    }

    private async void DoubleBracketsMultipleChoiceClick(object? sender, RoutedEventArgs e)
    {
        OpenPopUp(new ExpDoubleBracketsMultipleChoice());
    }

    private async void SingleBracketMultipleChoiceClick(object? sender, RoutedEventArgs e)
    {
        OpenPopUp(new ExpSingleBracketMultipleChoice());
    }

    private async void FactIntoSingleBracketMultipleChoiceClick(object? sender, RoutedEventArgs e)
    {
        OpenPopUp(new FactIntoSingleBracketMultipleChoice());
    }

    private async void LinearSimultaneousEqMultipleChoiceClick(object? sender, RoutedEventArgs e)
    {
        OpenPopUp(new LinearSimultaneousEqMultipleChoice());
    }

    private async void CollectingLikeTermsMultipleChoiceClick(object? sender, RoutedEventArgs e)
    {
        OpenPopUp(new CollectingLikeTermssMultipleChoice());
    }

    private async void RearrangeTheEquationMultipleChoiceClick(object? sender, RoutedEventArgs e)
    {
        OpenPopUp(new RearrangeTheEquationMultipleChoice());
    }
}