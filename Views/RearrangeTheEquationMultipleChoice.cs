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

// -----------------------------------------------------------------------------------------------
// Class Name: RearrangeTheEquationMultipleChoice
// Inherits: MultipleChoiceBase
// Description: This class represents the multiple choice quiz window for the 'rearranging equations' topic.
//              It initializes the quiz by creating an instance of the RearrangeTheEquation question type
//              and passing it to the MultipleChoiceBase constructor.
// -----------------------------------------------------------------------------------------------

public partial class RearrangeTheEquationMultipleChoice : MultipleChoiceBase
{
    public RearrangeTheEquationMultipleChoice() : base(new RearrangeTheEquation())
    {
        
    }
}