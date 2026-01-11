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
// Description: This class represents a pop-up window that prompts the user to enter the number of
//              questions they would like to answer in a quiz. It includes input validation and
//              returns the user's input to the calling window.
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

    // OK button which validates the user's input and closes the pop-up

    private void OkButtonClick(object? sender, RoutedEventArgs e)
    {
        // Validates the user's input into the text box and stores the user's response in a variable if valid
        // Validates whether the input is an interger and if its greater than 0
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

    // Closes the pop-up when the cancel button is clicked and returns to the homepage  
    private void CancelButtonClick(object? sender, RoutedEventArgs e)
    {
        Close(null);
    }

    // Static helper method to make it easy to call anywhere and use with any of the windows
    public static async Task<int?> ShowDialogAsync(Window parent)
    {
        var dialog = new NumOfQuestionsWindow();
        return await dialog.ShowDialog<int?>(parent);
    }
}