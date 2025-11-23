using System;
using System.Collections.Generic;
using Avalonia.Controls;
using Avalonia.Interactivity;
using Microsoft.Data.Sqlite;
using AlgebraRevisionApp.Views;
using Views;
using AppForMathsRevision.Views;

namespace AlgebraRevisionApp.Views;

// Algebra Homescreen page which opens up when the user clicks on the algebra section on the homescreen window

public partial class AlgebraHomeScreen : Window
{
    string[] topics = {"Linear Equation", "Quadratic Equation"};
    public AlgebraHomeScreen()
    {
        InitializeComponent();

        NumOfQuestionsWindow.QuestionCount = 0;

        MultipleChoiceBase.questionNumberVar = 1;

        MultipleChoiceBase.numberOfCorrect = 0;

        string path = "./algebrarevisionapp.db";

        using var connection = new SqliteConnection($"Data Source={path}");

        connection.Open();

        var command = connection.CreateCommand();

        foreach (var topic in topics)
        {
            command.CommandText = "SELECT exists(SELECT 1 FROM UserMultipleChoiceQuizProgress WHERE UserId = $userId AND Topic = $topic) AS record_exists";
            command.Parameters.AddWithValue("$userId", UserSession.Id);
            command.Parameters.AddWithValue("$topic", topic);

            long record_exists = (long)command.ExecuteScalar();

            if (record_exists == 1)
            {
                command.CommandText = "SELECT EMA_Latest FROM UserMultipleChoiceQuizProgress WHERE UserId = $userId AND Topic = $topic";

                if (topic == "Linear Equation")
                {
                    LinearEquationsProficiency.Value = (double)command.ExecuteScalar();
                }
                else if (topic == "Quadratic Equation")
                {
                    QuadraticEquationsProficiency.Value = (double)command.ExecuteScalar();
                }
            }
            else
            {
                if (topic == "Linear Equation")
                {
                    LinearEquationsProficiency.Value = 0;
                }
                else if (topic == "Quadratic Equation")
                {
                    QuadraticEquationsProficiency.Value = 0;
                }
            }

            command.Parameters.Clear();
        }
    }

    private void HomeButtonClick(object? sender, RoutedEventArgs e)
    {
        var window = new HomeScreenWindow();
        window.Show();
        this.Close();
    }

    private void LogoutClick(object? sender, RoutedEventArgs e)
    {
        UserSession.Id = 0;

        var window = new MainWindow();
        window.Show();
        this.Close();
    }

    private async void OpenPopUp(Window nameOfWindow)
    {
        // shows the pop-up to enter the number of questions the user would like to answer

        var numQuestionsWindow = new NumOfQuestionsWindow();

        int? numQuestions = await numQuestionsWindow.ShowDialog<int?>(this);
        
        if (numQuestions.HasValue)
        {
            // opens the 'NameOfWindow' multiple choice screen when the button is clicked and closes the algebra homescreen
            
            nameOfWindow.Show();
            this.Close();
        }
        else
        {
            var homeWindow = new AlgebraHomeScreen();
            homeWindow.Show();
            Close(); // close the current window
        }
    }

    private async void LinearEqMultipleChoiceClick(object? sender, RoutedEventArgs e)
    {
        OpenPopUp(new LinearEqMultipleChoice());
    }

    private async void QuadraticEqMultipleChoiceClick(object? sender, RoutedEventArgs e)
    {
        OpenPopUp(new QuadraticEqMultipleChoice());
    }
}