using System;
using System.Collections.Generic;
using System.Linq;
using System.Windows.Forms.DataVisualization.Charting;
using Lab1.Configure;

namespace Lab1.Transformations
{
    public static class Modifying
    {
        private static Chart _projectChart;
        private static Dictionary<string, List<string>> _neighborsDictionary;

        public static void ConfigureModifying(Chart projectChart)
        {
            _projectChart = projectChart;
            _neighborsDictionary = new Dictionary<string, List<string>>();

            var figureSeries = projectChart.Series.Where(series => series.Name.Contains("PartModel")).ToArray();

            foreach (var part in figureSeries)
            {
                var partModelName = part.Name;

                var neighbors = FindNeighbors(partModelName);

                _neighborsDictionary[partModelName] = neighbors;
            }
        }

        public static void DoModifying(string element, double newSize)
        {
            var series = _projectChart.Series.FindByName(element);

            var neighbors = _neighborsDictionary[element];

            var neighborSeries = neighbors.Select(neighbor => neighbor)
                .Select(neighborSeriesName => _projectChart.Series.FindByName(neighborSeriesName))
                .Where(neighborSeriesItem => neighborSeriesItem != null).ToList();


            if (series != null && series.Points.Count == 2) // лінія
            {
                ResizeLine(series, neighborSeries, newSize);
            }
            else // дуга
            {
                ResizeArc(series, neighborSeries, newSize);
            }
        }

        private static List<string> FindNeighbors(string partModelName)
        {
            var neighbors = new List<string>();

            var series = _projectChart.Series;

            var partSeries = series.FirstOrDefault(s => s.Name == partModelName);

            if (partSeries == null) return neighbors;
            foreach (var segment in series)
            {
                if (Equals(segment, partSeries)) continue;
                if (Math.Abs(segment.Points[0].XValue - partSeries.Points[partSeries.Points.Count - 1].XValue) < 0.1 &&
                    Math.Abs(segment.Points[0].YValues[0] - partSeries.Points[partSeries.Points.Count - 1].YValues[0]) <
                    0.1 ||
                    Math.Abs(segment.Points[0].XValue - partSeries.Points[0].XValue) < 0.1 &&
                    Math.Abs(segment.Points[0].YValues[0] - partSeries.Points[0].YValues[0]) < 0.1 ||
                    Math.Abs(segment.Points[segment.Points.Count - 1].XValue - partSeries.Points[0].XValue) < 0.1 &&
                    Math.Abs(segment.Points[segment.Points.Count - 1].YValues[0] - partSeries.Points[0].YValues[0]) <
                    0.1 ||
                    Math.Abs(segment.Points[segment.Points.Count - 1].XValue -
                             partSeries.Points[partSeries.Points.Count - 1].XValue) < 0.1 &&
                    Math.Abs(segment.Points[segment.Points.Count - 1].YValues[0] -
                             partSeries.Points[partSeries.Points.Count - 1].YValues[0]) < 0.1)
                {
                    neighbors.Add(segment.Name);
                }
            }

            return neighbors;
        }


        private static void ResizeLine(Series series, List<Series> neighbors, double size)
        {
            var x1 = series.Points[0].XValue;
            var y1 = series.Points[0].YValues[0];
            var x2 = series.Points[1].XValue;
            var y2 = series.Points[1].YValues[0];

            var centerX = (x1 + x2) / 2;
            var centerY = (y1 + y2) / 2;

            var length = Math.Sqrt(Math.Pow(x2 - x1, 2) + Math.Pow(y2 - y1, 2));

            var lengthScale = size / length;

            var modifyX1 = centerX + (x1 - centerX) * lengthScale;
            var modifyY1 = centerY + (y1 - centerY) * lengthScale;
            var modifyX2 = centerX + (x2 - centerX) * lengthScale;
            var modifyY2 = centerY + (y2 - centerY) * lengthScale;

            series.Points[0].XValue = modifyX1;
            series.Points[0].YValues[0] = modifyY1;
            series.Points[1].XValue = modifyX2;
            series.Points[1].YValues[0] = modifyY2;

            foreach (var neighbor in neighbors)
            {
                // Якщо сусід - це дуга
                if (neighbor.Points.Count > 2)
                {
                    UpdateNeighborArc(neighbor, x1, y1, x2, y2, modifyX1, modifyY1, modifyX2, modifyY2);
                }
                else // Якщо сусід - це лінія
                {
                    UpdateNeighborLine(neighbor, x1, y1, x2, y2, modifyX1, modifyY1, modifyX2, modifyY2);
                }
            }
        }

        private static void UpdateNeighborLine(Series neighbor, double x1, double y1, double x2, double y2,
            double modifyX1,
            double modifyY1, double modifyX2, double modifyY2)
        {
            foreach (var point in neighbor.Points)
            {
                if (Math.Abs(point.XValue - x1) < 0.1 && Math.Abs(point.YValues[0] - y1) < 0.1)
                {
                    point.XValue = modifyX1;
                    point.YValues[0] = modifyY1;
                }
                else if (Math.Abs(point.XValue - x2) < 0.1 && Math.Abs(point.YValues[0] - y2) < 0.1)
                {
                    point.XValue = modifyX2;
                    point.YValues[0] = modifyY2;
                }
            }
        }

        private static void UpdateNeighborArc(Series neighbor, double x1, double y1, double x2, double y2,
            double modifyX1,
            double modifyY1, double modifyX2, double modifyY2)
        {
            var firstX = neighbor.Points[0].XValue;
            var firstY = neighbor.Points[0].YValues[0];
            var lastX = neighbor.Points[neighbor.Points.Count - 1].XValue;
            var lastY = neighbor.Points[neighbor.Points.Count - 1].YValues[0];

            double touchingX, touchingY, nonTouchingX, nonTouchingY, newEndArcX, newEndArcY;

            if (Math.Abs(firstX - x1) < 0.1 && Math.Abs(firstY - y1) < 0.1 ||
                Math.Abs(firstX - x2) < 0.1 && Math.Abs(firstY - y2) < 0.1)
            {
                touchingX = firstX;
                touchingY = firstY;
                nonTouchingX = lastX;
                nonTouchingY = lastY;
            }
            else
            {
                touchingX = lastX;
                touchingY = lastY;
                nonTouchingX = firstX;
                nonTouchingY = firstY;
            }

            if (Math.Abs(touchingX - x1) < 0.1 && Math.Abs(touchingY - y1) < 0.1)
            {
                newEndArcX = modifyX1;
                newEndArcY = modifyY1;
            }
            else
            {
                newEndArcX = modifyX2;
                newEndArcY = modifyY2;
            }

            var newRadius =
                Math.Sqrt(Math.Pow(nonTouchingX - newEndArcX, 2) + Math.Pow(nonTouchingY - newEndArcY, 2)) / 2;

            var centerX = (nonTouchingX + newEndArcX) / 2;
            var centerY = (nonTouchingY + newEndArcY) / 2;

            var startAngle = Math.Atan2(nonTouchingY - centerY, nonTouchingX - centerX) * (180 / Math.PI);
            var endAngle = Math.Atan2(newEndArcY - centerY, newEndArcX - centerX) * (180 / Math.PI);

            if (Math.Abs(startAngle) > Math.Abs(endAngle))
            {
                if (startAngle < 0)
                {
                    startAngle += 360;
                    startAngle %= 360;
                }
            }

            if (Math.Abs(startAngle) < Math.Abs(endAngle))
            {
                if (endAngle < 0)
                {
                    endAngle += 360;
                    endAngle %= 360;
                }
            }

            _projectChart.Series.Remove(_projectChart.Series.First(series => series.Name.Equals(neighbor.Name)));

            ConfigureModel.PaintArc(_projectChart, centerX, centerY, newRadius, startAngle, endAngle, neighbor.Name);
        }

        private static void ResizeArc(Series series, List<Series> neighbors, double size)
        {
            var firstX = series.Points[0].XValue;
            var firstY = series.Points[0].YValues[0];
            var lastX = series.Points[series.Points.Count - 1].XValue;
            var lastY = series.Points[series.Points.Count - 1].YValues[0];

            if (Math.Abs(firstX - lastX) < 0.1) // коло
            {
                var centerX = (series.Points[0].XValue +
                               series.Points[series.Points.Count / 2].XValue) / 2;
                var centerY = (series.Points[0].YValues[0] +
                               series.Points[series.Points.Count / 2].YValues[0]) / 2;

                foreach (var point in series.Points)
                {
                    var angle = Math.Atan2(point.YValues[0] - centerY, point.XValue - centerX);
                    point.XValue = centerX + size * Math.Cos(angle);
                    point.YValues[0] = centerY + size * Math.Sin(angle);
                }
            }
            else // дуга 
            {
                var centerX = (firstX + lastX) / 2;
                var centerY = (firstY + lastY) / 2;

                var radius = Math.Sqrt(Math.Pow(firstX - centerX, 2) + Math.Pow(firstY - centerY, 2));

                var newRadius = radius + (size - radius);

                foreach (var neighbour in neighbors)
                {
                    foreach (var point in neighbour.Points)
                    {
                        if (Math.Abs(point.XValue - series.Points[0].XValue) < 0.1 &&
                            Math.Abs(point.YValues[0] - series.Points[0].YValues[0]) < 0.1 ||
                            Math.Abs(point.XValue - series.Points[series.Points.Count - 1].XValue) < 0.1 &&
                            Math.Abs(point.YValues[0] - series.Points[series.Points.Count - 1].YValues[0]) <
                            0.1)
                        {
                            var neighborAngle = Math.Atan2(point.YValues[0] - centerY, point.XValue - centerX);
                            point.XValue = centerX + newRadius * Math.Cos(neighborAngle);
                            point.YValues[0] = centerY + newRadius * Math.Sin(neighborAngle);
                        }
                    }
                }

                foreach (var point in series.Points)
                {
                    var angle = Math.Atan2(point.YValues[0] - centerY, point.XValue - centerX);
                    point.XValue = centerX + newRadius * Math.Cos(angle);
                    point.YValues[0] = centerY + newRadius * Math.Sin(angle);
                }
            }
        }
    }
}