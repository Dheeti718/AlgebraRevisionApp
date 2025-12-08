using System;
using System.Security.Cryptography.X509Certificates;
using Avalonia.Animation;
using Avalonia.Controls;
using Avalonia.Interactivity;
using Avalonia.Media;
using Avalonia.Metadata;
using Fractions;
using Tmds.DBus.Protocol;
using AlgebraRevisionApp.Views;
using Views;
using AppForMathsRevision.Views;


namespace AlgebraRevisionApp.Views;

// LinearEq page which opens up when the user clicks on the algebra section on the homescreen window

public partial class MultipleChoiceBase : Window
{
    string optionSelected;

    // variable to store the question number
    public static int questionNumberVar = 1;

    public static int numberOfCorrect;

    // stores the name of the topic the user has decided to take a quiz for 
    public static string topic;

    Question QuestionType;

    public MultipleChoiceBase(Question questionType)
    {
        InitializeComponent();

        // prevents this window from being resized
        this.CanResize = false;

        QuestionType = questionType;

        var questionNum = this.FindControl<TextBlock>("questionNum");
        questionNum.Text = Convert.ToString(questionNumberVar);

        // fills the space text block space created with a question correctly formatted

        var questionBlock = this.FindControl<TextBlock>("question");
        questionBlock.Text = QuestionType.GenerateQuestion();

        // shuffles the array of answer options  

        string[] options = QuestionType.ShuffleOptions(QuestionType.AnswerOptions());

        // inputs each answer option generated into separate buttons

        var choice1 = this.FindControl<Button>("choice1");
        choice1.Content = options[0];

        var choice2 = this.FindControl<Button>("choice2");
        choice2.Content = options[1];

        var choice3 = this.FindControl<Button>("choice3");
        choice3.Content = options[2];

        var choice4 = this.FindControl<Button>("choice4");
        choice4.Content = options[3];
    }

    // sets the background colour of the button based on which button is clicked
    // inputs the contents of the button selected into a variable to allow checking of the answer

    private void HomeButtonClick(object? sender, RoutedEventArgs e)
    {
        var window = new AlgebraHomeScreen();
        window.Show();
        this.Close();

        //questionNumberVar = 1;
    }
    
    private void CheckButtonClick(object? sender, RoutedEventArgs e)
    {
        if (feedback.Text == null)
        {
            choice1.IsEnabled = false;
            choice2.IsEnabled = false;
            choice3.IsEnabled = false;
            choice4.IsEnabled = false;

            if (optionSelected == QuestionType.correctOption)
            {
                feedback.Text = "Well done!";
                feedback.Foreground = Brushes.ForestGreen;
                numberOfCorrect++;
                
            }
            else
            {
                feedback.Text = $"The correct answer is {QuestionType.correctOption}";
                feedback.Foreground = Brushes.IndianRed;
            }
            check.IsVisible = false;
            next.IsVisible = true;
        }
    }

    private void NextButtonClick(object? sender, RoutedEventArgs e)
    {

        if (QuestionType is LinearEquation)
        {
            topic = "Linear Equation";
        }
        else if (QuestionType is QuadraticEquation)
        {
            topic = "Quadratic Equation";
        }
        else if (QuestionType is ExpDoubleBrackets)
        {
            topic = "Expanding Double Brackets";
        }
        else if (QuestionType is ExpSingleBracket)
        {
            topic = "Expanding Single Bracket";
        }
        else if (QuestionType is FactIntoSingleBracket)
        {
            topic = "Factorise into Single Bracket";
        }

        questionNumberVar++;

        if (questionNumberVar <= NumOfQuestionsWindow.QuestionCount)
        {
            MultipleChoiceBase window;

            if (QuestionType is LinearEquation)
            {
                window = new LinearEqMultipleChoice();
            }
            else if (QuestionType is QuadraticEquation)
            {
                window = new QuadraticEqMultipleChoice();
            }
            else if (QuestionType is ExpDoubleBrackets)
            {
                window = new ExpDoubleBracketsMultipleChoice();
            }
            else if (QuestionType is ExpSingleBracket)
            {
                window = new ExpSingleBracketMultipleChoice();
            }
            else if (QuestionType is FactIntoSingleBracket)
            {
                window = new FactIntoSingleBracketMultipleChoice();
            }
            else
            {
                window = new ExpSingleBracketMultipleChoice();
            }

            window.Show();
            this.Close();
            check.IsVisible = true;
            next.IsVisible = false;
        }
        else
        {
            var window = new QuizCompletionBase();
            window.Show();
            this.Close();
        }
    }

    private void SelectedButton(Button selected)
    {
        choice1.Background = choice2.Background = choice3.Background = choice4.Background = new SolidColorBrush(Color.Parse("#fbceb0"));
        choice1.Foreground = choice2.Foreground = choice3.Foreground = choice4.Foreground = Brushes.Black;

        selected.Background = new SolidColorBrush(Color.Parse("#f4690b"));
        selected.Foreground = Brushes.White;
    }

    private void Choice1Click(object? sender, RoutedEventArgs e)
    {
        SelectedButton(choice1);

        optionSelected = (string)choice1.Content;
    }

    private void Choice2Click(object? sender, RoutedEventArgs e)
    {
        SelectedButton(choice2);

        optionSelected = (string)choice2.Content;
    }

    private void Choice3Click(object? sender, RoutedEventArgs e)
    {
        SelectedButton(choice3);

        optionSelected = (string)choice3.Content;
    }

    private void Choice4Click(object? sender, RoutedEventArgs e)
    {
        SelectedButton(choice4);

        optionSelected = (string)choice4.Content;
    }
}