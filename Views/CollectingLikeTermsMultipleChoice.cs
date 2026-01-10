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
// Class Name: CollectingLikeTermssMultipleChoice
// Inherits: MultipleChoiceBase
// Description: This class represents the multiple choice quiz window for the 'collecting like terms' topic.
//              It initializes the quiz by creating an instance of the CollectingLikeTerms question type
//              and passing it to the MultipleChoiceBase constructor.
// -----------------------------------------------------------------------------------------------
public partial class CollectingLikeTermssMultipleChoice : MultipleChoiceBase
{
    public CollectingLikeTermssMultipleChoice() : base(new CollectingLikeTerms())
    {
        
    }
}