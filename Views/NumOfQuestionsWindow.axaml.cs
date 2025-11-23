using AlgebraRevisionApp.Views;
using Avalonia;
using Avalonia.Controls;
using Avalonia.Interactivity;
using Avalonia.Markup.Xaml;
using System;
using System.Threading.Tasks;

namespace Views;

public partial class NumOfQuestionsWindow : Window
{
    public static int QuestionCount;

    public NumOfQuestionsWindow()
    {
        InitializeComponent();
        this.CanResize = false;
    }

    private void OkButtonClick(object? sender, RoutedEventArgs e)
    {
        // var numOfQuestionsBox = this.FindControl<TextBox>("NumOfQuestionsBox")?.Text;
        // var validationMessage = this.FindControl<TextBlock>("ValidationMessage")?.Text;

        // validates the user's input into the text box and stores the user's response in a variable if valid
        // validates whether the input is an interger and if its greater than 0
        // closes the pop-up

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

    // closes the pop-up when the cancel button is clicked and returns to the homepage  
    private void CancelButtonClick(object? sender, RoutedEventArgs e)
    {
        Close(null);
    }

    // static helper method to make it easy to call anywhere and use with any of the windows
    public static async Task<int?> ShowDialogAsync(Window parent)
    {
        var dialog = new NumOfQuestionsWindow();
        return await dialog.ShowDialog<int?>(parent);
    }
}