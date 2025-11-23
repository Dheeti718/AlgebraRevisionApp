using System;
using System.Security.Cryptography.X509Certificates;
using AlgebraRevisionApp;
using AlgebraRevisionApp.Views;
using Avalonia.Controls;
using Avalonia.Interactivity;
using Avalonia.Media;
using Avalonia.Metadata;
using Fractions;
using Tmds.DBus.Protocol;

namespace AppForMathsRevision.Views;

// QuadraticEq page which opens up when the user clicks on the linear equation button on the algebra homescreen window
// inherits from the MultipleChoiceBase class

public partial class QuadraticEqMultipleChoice : MultipleChoiceBase
{
    public QuadraticEqMultipleChoice() : base(new QuadraticEquation())
    {
        
    }
}