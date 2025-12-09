using System;
using System.Security.Cryptography.X509Certificates;
using AlgebraRevisionApp;
using AlgebraRevisionApp.Views;
using Avalonia.Animation;
using Avalonia.Controls;
using Avalonia.Interactivity;
using Avalonia.Media;
using Avalonia.Metadata;
using Tmds.DBus.Protocol;

namespace AppForMathsRevision.Views;

// ExpDoubleBrackets page which opens up when the user clicks on the expanding double brackets button on the algebra homescreen window
// inherits from the MultipleChoiceBase class
public partial class LinearSimultaneousEqMultipleChoice : MultipleChoiceBase
{
    public LinearSimultaneousEqMultipleChoice() : base(new LinearSimultaneousEquations())
    {
        
    }
}