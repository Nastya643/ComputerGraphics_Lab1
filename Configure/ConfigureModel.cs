using System;
using System.Drawing;
using System.Windows.Forms.DataVisualization.Charting;
using Lab1.Transformations;

namespace Lab1.Configure
{
    public static class ConfigureModel
    {
        public static void Paint(Chart projectChart)
        {
            var iteration = 1;

            PaintLine(projectChart, 0, 0, 60, 0, $"PartModel{iteration++}");
            PaintLine(projectChart, 60, 0, 60, 80, $"PartModel{iteration++}");
            PaintArc(projectChart, 30, 80, 30, 0, 180, $"PartModel{iteration++}");
            PaintLine(projectChart, 0, 0, 0, 80, $"PartModel{iteration++}");


            PaintArc(projectChart, 30, 80, 25, 0, 360, $"PartModel{iteration++}");

            PaintArc(projectChart, 30, 80, 20, 0, 360, $"PartModel{iteration++}");

            PaintArc(projectChart, 10, 34, 5, 0, 360, $"PartModel{iteration++}");
            PaintArc(projectChart, 50, 34, 5, 0, 360, $"PartModel{iteration++}");

            PaintArc(projectChart, 30, 14, 9, 0, 360, $"PartModel{iteration++}");

            PaintLine(projectChart, 25, 55, 25, 45, $"PartModel{iteration++}");
            PaintLine(projectChart, 35, 55, 35, 45, $"PartModel{iteration++}");
            PaintLine(projectChart, 25, 45, 35, 45, $"PartModel{iteration}");
            Translation.DoTranslation(projectChart, 10, 10);
        }


        private static void PaintLine(Chart projectChart, double x1, double y1, double x2, double y2, string name)
        {
            var line = new Series
            {
                Name = name,
                ChartType = SeriesChartType.Line,
                BorderWidth = 3,
                Color = Color.Black
            };

            line.Points.AddXY(x1, y1);
            line.Points.AddXY(x2, y2);

            projectChart.Series.Add(line);
        }


        public static void PaintArc(Chart projectChart, double centerX, double centerY, double radius,
            double startDegrees, double endDegrees, string name)
        {
            var startAngle = startDegrees * Math.PI / 180;
            var endAngle = endDegrees * Math.PI / 180;
            var numPoints = Math.Abs((int)(endDegrees - startDegrees));


            var arc = new Series
            {
                Name = name,
                ChartType = SeriesChartType.Line,
                BorderWidth = 3,
                Color = Color.Black
            };

            for (var i = 0; i <= numPoints; i++)
            {
                var angle = startAngle + (endAngle - startAngle) * i / numPoints;
                var x = centerX + radius * Math.Cos(angle);
                var y = centerY + radius * Math.Sin(angle);
                arc.Points.AddXY(x, y);
            }

            projectChart.Series.Add(arc);
        }
    }
}