    using System;
    using System.Collections.Generic;
    using System.Linq;
    using Avalonia.Controls;
    using CommunityToolkit.Mvvm.ComponentModel;
    using LiveChartsCore;
    using LiveChartsCore.Defaults;
    using LiveChartsCore.Kernel.Sketches;
    using LiveChartsCore.Measure;
    using LiveChartsCore.SkiaSharpView;
    using LiveChartsCore.SkiaSharpView.Painting;
    using LiveChartsCore.SkiaSharpView.VisualElements;
    using SkiaSharp;


    namespace AlgebraRevisionApp.ViewModels;
    public class ChartViewModel
    {
        public ISeries[] Series { get; set; }
        public Axis[] XAxes { get; }
        public Axis[] YAxes { get; }

        public LabelVisual Title {get; set;} = new LabelVisual
        {
            Text = "Algebra Questions Accuracy",
            TextSize = 18,
            Padding = new LiveChartsCore.Drawing.Padding(15),
            Paint = new SolidColorPaint(SKColors.DarkSlateGray),
        };

        public ChartViewModel()
        {
            var graphData = new GraphData().GetGraphData();

            var points = graphData
            .OrderBy(g => g.Date)
            .Select(g => new DateTimePoint(g.Date, g.AccuracyPercentage))
            .ToList();

            Series = new ISeries[]
            {
                new LineSeries<DateTimePoint>
                {
                    Values = points,
                    Fill = null,
                    Stroke = new SolidColorPaint(SKColor.Parse("#fbceb0")) { StrokeThickness = 4 },
                    GeometrySize = 10,
                    GeometryStroke = new SolidColorPaint(SKColor.Parse("#f4690b")) { StrokeThickness = 6 },
                    GeometryFill = new SolidColorPaint(SKColor.Parse("#f4690b"))
                }
            };

            XAxes = new []
            {
                new DateTimeAxis(TimeSpan.FromDays(1), date => date.ToString("dd MMM yy"))
                {
                    LabelsRotation = 45
                }
            };

            YAxes = new []
            {
                new Axis
                {
                    MinLimit = 0,
                    MaxLimit = 100,
                    Labeler = val => $"{val} %"
                }
            };
        }

        // public ISeries[] Series { get; set; } = new ISeries[]
        // {
        //     new LineSeries<DateTimePoint>
        //     {
        //         Values = new DateTimePoint[]
        //         {
        //             new DateTimePoint(new DateTime(2025, 1, 1), 30),
        //             new DateTimePoint(new DateTime(2025, 1, 2), 16),
        //             new DateTimePoint(new DateTime(2025, 1, 3), 53),
        //             new DateTimePoint(new DateTime(2025, 1, 4), 35),
        //             new DateTimePoint(new DateTime(2025, 1, 5), 59),
        //             new DateTimePoint(new DateTime(2025, 1, 6), 81),
        //             new DateTimePoint(new DateTime(2025, 1, 7), 26)
        //         },
        //         Fill = null,
        //         Stroke = new SolidColorPaint(SKColor.Parse("#fbceb0")) { StrokeThickness = 4 },
        //         GeometrySize = 10,
        //         GeometryStroke = new SolidColorPaint(SKColor.Parse("#f4690b")) { StrokeThickness = 6 },
        //         GeometryFill = new SolidColorPaint(SKColor.Parse("#f4690b"))
        //     }, 
        // };

        // public LabelVisual Title {get; set;} = new LabelVisual
        // {
        //     Text = "My Chart",
        //     TextSize = 25,
        //     Padding = new LiveChartsCore.Drawing.Padding(15),
        //     Paint = new SolidColorPaint(SKColors.DarkSlateGray),
        // };

        // public ICartesianAxis[] YAxes {get; set;} =
        // {
        //     new Axis
        //     {
        //         MinLimit = 0,
        //         MaxLimit = 100
        //     }
        // };

        // public ICartesianAxis[] XAxes { get; set; } = new ICartesianAxis[]
        // {
        //     new DateTimeAxis(TimeSpan.FromDays(1), date => date.ToString("dd/MM"))
        //     {
        //         LabelsRotation = 45
        //     }
        // };

    }