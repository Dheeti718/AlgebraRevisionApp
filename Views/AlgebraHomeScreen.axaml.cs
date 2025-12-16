using System;
using System.Collections.Generic;
using Avalonia.Controls;
using Avalonia.Interactivity;
using Microsoft.Data.Sqlite;
using AlgebraRevisionApp.Views;
using Views;
using AppForMathsRevision.Views;

namespace AlgebraRevisionApp.Views;

// algebra homescreen page which opens up when the user clicks on the algebra section on the homescreen window

public partial class AlgebraHomeScreen : Window
{
    // list of topics for multiple choice quiz section
    List<string> topics = new List<string>();

    public AlgebraHomeScreen()
    {
        InitializeComponent();

        // prevents this window from being resized
        this.CanResize = false;

        // variable initialisation
        NumOfQuestionsWindow.QuestionCount = 0;

        MultipleChoiceBase.questionNumberVar = 1;

        MultipleChoiceBase.numberOfCorrect = 0;

        // list operation to add the topic names to the list of topics
        topics.Add("Linear Equation");
        topics.Add("Quadratic Equation");
        topics.Add("Expanding Double Brackets");
        topics.Add("Expanding Single Bracket");
        topics.Add("Factorise into Single Bracket");
        topics.Add("Linear Simultaneous Equations");
        topics.Add("Collecting Like Terms");
        topics.Add("Rearrange the Equation");

        // establises connection to the database 
        string path = "./algebrarevisionapp.db";

        using var connection = new SqliteConnection($"Data Source={path}");

        connection.Open();

        var command = connection.CreateCommand();

        // for loop to check if a record for each topic for each user exists
        foreach (var topic in topics)
        {
            command.CommandText = "SELECT exists(SELECT 1 FROM UserMultipleChoiceQuizProgress WHERE UserId = $userId AND Topic = $topic) AS record_exists";
            command.Parameters.AddWithValue("$userId", UserSession.Id);
            command.Parameters.AddWithValue("$topic", topic);

            long record_exists = (long)command.ExecuteScalar();

            if (record_exists == 1)
            {
                // assigns the value in the EMA_Latest field to the proficiency progress bar for each topic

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
                // assigns '0' to the proficiency progress bar if the topic record doesn't exist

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

    // returns back to the home screen when the home button is clicked
    private void HomeButtonClick(object? sender, RoutedEventArgs e)
    {
        var window = new HomeScreenWindow();
        window.Show();
        this.Close();
    }

    // logout button
    private void LogoutClick(object? sender, RoutedEventArgs e)
    {
        // resets the value in the variable that stores the Id of the current user logged in
        UserSession.Id = 0;

        // opens the login page
        var window = new MainWindow();
        window.Show();
        this.Close();
    }

    // function to display the window to enter the number of questions and then open the multiple choice quiz page
    private async void OpenPopUp(Window nameOfWindow)
    {
        // shows the pop-up to enter the number of questions the user would like to answer

        var numQuestionsWindow = new NumOfQuestionsWindow();

        // requires an interger input to be valid
        int? numQuestions = await numQuestionsWindow.ShowDialog<int?>(this);
        
        if (numQuestions.HasValue)
        {
            // opens the 'NameOfWindow' multiple choice screen when the button is clicked and the text block has a valid value
            // closes the algebra homescreen
            
            nameOfWindow.Show();
            this.Close();
        }
        else
        {
            // else displays the algebra homescreen 

            var homeWindow = new AlgebraHomeScreen();
            homeWindow.Show();
            this.Close();
        }
    }

    // displays the pop-up to allow the user to enter the number of questions they would like to answer for a topic
    // proceeds to open the respective multiple choice quiz screen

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