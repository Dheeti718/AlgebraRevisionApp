using AlgebraRevisionApp.Views;
using Avalonia;
using Avalonia.Controls;
using Avalonia.Interactivity;
using Avalonia.Markup.Xaml;
using System;
using System.Threading.Tasks;

namespace Views;

// -----------------------------------------------------------------------------------------------
// Class Name: NumOfQuestionsWindow
// Inherits: Window
// Description: This class represents a pop-up window that prompts the user to enter
//              the number of questions they wish to answer in a quiz. It includes
//              input validation to ensure the entered value is a positive integer.
// -----------------------------------------------------------------------------------------------

public partial class NumOfQuestionsWindow : Window
{
    public static int QuestionCount;

    public NumOfQuestionsWindow()
    {
        InitializeComponent();

        // Prevents the pop up window from being resized
        this.CanResize = false;
    }

    // Validates the user's input when the OK button is clicked and closes the pop-up

    private void OkButtonClick(object? sender, RoutedEventArgs e)
    {
        // Validates the user's input in the text box and stores the user's response in a variable if valid
        // Validates whether the input is an integer and if it's greater than 0
        // Closes the pop-up

        if (int.TryParse(NumOfQuestionsBox.Text, out int num) && num > 0)
        {
            QuestionCount = num;
            Close(QuestionCount);
        }
        else
        {
            NumOfQuestionsBox.Text = string.Empty;
            ValidationMessage.Text = "Please enter a valid number";
        }
    }

    // Closes the pop-up when the Cancel button is clicked and returns to the homepage
    private void CancelButtonClick(object? sender, RoutedEventArgs e)
    {
        Close(null);
    }

    // -----------------------------------------------------------------------------------------------
    // Function Name: ShowDialogAsync
    // Inputs: Window parent - the parent window from which the pop-up is opened
    // Description: This static method displays the NumOfQuestionsWindow as a dialog from the specified parent window.
    //              It returns the number of questions entered by the user if valid, or null if the dialog is cancelled.
    // -----------------------------------------------------------------------------------------------
    
    public static async Task<int?> ShowDialogAsync(Window parent)
    {
        var dialog = new NumOfQuestionsWindow();
        return await dialog.ShowDialog<int?>(parent);
    }
}