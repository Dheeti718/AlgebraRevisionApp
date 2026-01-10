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

// -----------------------------------------------------------------------------------------------
// Class Name: ExpSingleBracketMultipleChoice
// Inherits: MultipleChoiceBase
// Description: This class represents the multiple choice quiz window for the 'expanding single bracket' topic.
//              It initializes the quiz by creating an instance of the ExpSingleBracket question type
//              and passing it to the MultipleChoiceBase constructor.
// -----------------------------------------------------------------------------------------------
public partial class ExpSingleBracketMultipleChoice : MultipleChoiceBase
{
    public ExpSingleBracketMultipleChoice() : base(new ExpSingleBracket())
    {
        
    }
}