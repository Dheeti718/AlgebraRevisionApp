using CommunityToolkit.Mvvm.ComponentModel;
using LiveChartsCore;
using LiveChartsCore.SkiaSharpView;
using LiveChartsCore.SkiaSharpView.Painting;
using LiveChartsCore.SkiaSharpView.VisualElements;
using SkiaSharp;

namespace AlgebraRevisionApp.ViewModels;
public class ChartViewModel : ObservableObject
{
    public ISeries[] Series { get; set; } = new ISeries[]
    {
        new LineSeries<double>
        {
            Values = new double[] { 2, 1, 3, 5, 3, 4, 6 },
            Fill = null,
            Stroke = new SolidColorPaint(SKColor.Parse("#fbceb0")) { StrokeThickness = 4 },
            GeometrySize = 10,
            GeometryStroke = new SolidColorPaint(SKColor.Parse("#f4690b")) { StrokeThickness = 6 },
            GeometryFill = new SolidColorPaint(SKColor.Parse("#f4690b"))
        }
    };

    public LabelVisual Title {get; set;} = new LabelVisual
    {
        Text = "My Chart",
        TextSize = 25,
        Padding = new LiveChartsCore.Drawing.Padding(15),
        Paint = new SolidColorPaint(SKColors.DarkSlateGray),
    };

}