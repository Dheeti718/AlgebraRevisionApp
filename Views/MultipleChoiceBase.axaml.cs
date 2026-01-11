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

// -----------------------------------------------------------------------------------------------
// Class Name: MultipleChoiceBase
// Inherits: Window
// Description: This class serves as the base for multiple choice quiz pages for various algebra topics.
//              It handles the display of questions, answer options, and user interactions such as
//              selecting answers and navigating through the quiz.
// -----------------------------------------------------------------------------------------------

public partial class MultipleChoiceBase : Window
{
    string optionSelected;

    // Variable to store the question number
    public static int questionNumberVar = 1;

    public static int numberOfCorrect;

    // Stores the name of the topic the user has decided to take a quiz for 
    public static string topic;

    Question QuestionType;

    // -----------------------------------------------------------------------------------------------
    // Method Name: MultipleChoiceBase
    // Description: This constructor initializes the multiple choice quiz page with the specified
    //              question type. It sets up the UI elements, including the question text and
    //              answer options, and prepares the page for user interaction.
    // -----------------------------------------------------------------------------------------------

    public MultipleChoiceBase(Question questionType)
    {
        InitializeComponent();

        // Prevents this window from being resized
        this.CanResize = false;

        QuestionType = questionType;

        var questionNum = this.FindControl<TextBlock>("questionNum");
        questionNum.Text = Convert.ToString(questionNumberVar);

        // Fills the space text block space created with a question correctly formatted
        var questionBlock = this.FindControl<TextBlock>("question");
        questionBlock.Text = QuestionType.GenerateQuestion();

        // Shuffles the array of answer options  

        string[] options = QuestionType.ShuffleOptions(QuestionType.AnswerOptions());

        // Inputs each answer option generated into the separate buttons displayed on the screen
        var choice1 = this.FindControl<Button>("choice1");
        choice1.Content = options[0];

        var choice2 = this.FindControl<Button>("choice2");
        choice2.Content = options[1];

        var choice3 = this.FindControl<Button>("choice3");
        choice3.Content = options[2];

        var choice4 = this.FindControl<Button>("choice4");
        choice4.Content = options[3];
    }

    // Opens the algebra home screen when the home button on the screen is clicked 

    private void HomeButtonClick(object? sender, RoutedEventArgs e)
    {
        var window = new AlgebraHomeScreen();
        window.Show();
        this.Close();
    }

    // Checks if the answer selected by the user is correct when the check button is clicked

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


    // Displays the next question or the quiz completion screen when the next button is clicked

    private void NextButtonClick(object? sender, RoutedEventArgs e)
    {
        // Sets the topic variable based on the type of question being answered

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
        else if (QuestionType is LinearSimultaneousEquations)
        {
            topic = "Linear Simultaneous Equations";
        }
        else if (QuestionType is CollectingLikeTerms)
        {
            topic = "Collecting Like Terms";
        }
        else if (QuestionType is RearrangeTheEquation)
        {
            topic = "Rearrange the Equation";
        }

        // Increases the question number by one when the next button is clicked 
        questionNumberVar++;

        // Checks if the current question number is less than or equal to the number of questions inputed by the user before starting the quiz
        // Displays another question based on the current topic if the question number is less than or equal to the number of questions inputed by the user before starting the quiz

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
            else if (QuestionType is LinearSimultaneousEquations)
            {
                window = new LinearSimultaneousEqMultipleChoice();
            }
            else if (QuestionType is CollectingLikeTerms)
            {
                window = new CollectingLikeTermssMultipleChoice();
            }
            else if (QuestionType is RearrangeTheEquation)
            {
                window = new RearrangeTheEquationMultipleChoice();
            }
            else
            {
                window = new LinearEqMultipleChoice();
            }

            window.Show();
            this.Close();
            check.IsVisible = true;
            next.IsVisible = false;
        }
        // Displays the quiz completion screen otherwise
        else
        {
            var window = new QuizCompletionBase();
            window.Show();
            this.Close();
        }
    }

    // Sets the background colour of the button based on which button is clicked and resets the colour of the other buttons

    private void SelectedButton(Button selected)
    {
        choice1.Background = choice2.Background = choice3.Background = choice4.Background = new SolidColorBrush(Color.Parse("#fbceb0"));
        choice1.Foreground = choice2.Foreground = choice3.Foreground = choice4.Foreground = Brushes.Black;

        selected.Background = new SolidColorBrush(Color.Parse("#f4690b"));
        selected.Foreground = Brushes.White;
    }

    // Inputs the contents of the button selected into a variable to allow the user's answer to be checked 
    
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