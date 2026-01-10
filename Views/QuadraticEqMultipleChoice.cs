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

// -----------------------------------------------------------------------------------------------
// Class Name: QuadraticEqMultipleChoice
// Inherits: MultipleChoiceBase
// Description: This class represents the multiple choice quiz window for the 'quadratic equations' topic.
//              It initializes the quiz by creating an instance of the QuadraticEquation question type
//              and passing it to the MultipleChoiceBase constructor.
// -----------------------------------------------------------------------------------------------

public partial class QuadraticEqMultipleChoice : MultipleChoiceBase
{
    public QuadraticEqMultipleChoice() : base(new QuadraticEquation())
    {
        
    }
}