using System.Drawing;
using System.Linq;
using System.Windows.Forms.DataVisualization.Charting;

namespace Lab1.Transformations
{
    public static class Affine
    {
        private static (double, double) UseAffine(double x, double y, double xx, double xy, double yx,
            double yy, double ox, double oy)
        {
            var newX = xx * x + yx * y + ox;
            var newY = xy * x + yy * y + oy;

            return (newX, newY);
        }

        public static void DoAffine(Chart projectChart, double xx, double xy, double yx, double yy, double ox,
            double oy)
        {
            projectChart.ChartAreas[0].AxisX.MajorGrid.Enabled = false;
            projectChart.ChartAreas[0].AxisY.MajorGrid.Enabled = false;

            var model = projectChart.Series.Where(series => series.Name.Contains("PartModel")).ToArray();

            foreach (var series in model)
            {
                foreach (var point in series.Points)
                {
                    var (transformedX, transformedY) =
                        UseAffine(point.XValue, point.YValues[0], xx, xy, yx, yy, ox, oy);

                    point.XValue = transformedX;
                    point.YValues[0] = transformedY;
                }
            }

            var axis = projectChart.Series.Where(series => series.Name.Contains("Axes")).ToArray();

            foreach (var series in axis)
            {
                foreach (var point in series.Points)
                {
                    var (transformedX, transformedY) =
                        UseAffine(point.XValue, point.YValues[0], xx, xy, yx, yy, ox, oy);

                    point.XValue = transformedX;
                    point.YValues[0] = transformedY;
                }
            }

            DrawGrid(projectChart, xx, yy);
        }


        private static void DrawGrid(Chart projectChart, double xx, double yy)
        {
            var gridSeries = projectChart.Series.Where(series => series.Name.Contains("AffineGrid")).ToArray();

            foreach (var series in gridSeries)
            {
                projectChart.Series.Remove(series);
            }

            var axisXMax = (int)projectChart.ChartAreas[0].AxisX.Maximum;
            var axisYMax = (int)projectChart.ChartAreas[0].AxisY.Maximum;

            var scaleFactor = xx / yy;
            double xStep, yStep;
            if (xx > yy)
            {
                xStep = projectChart.ChartAreas[0].AxisX.Interval;
                yStep = projectChart.ChartAreas[0].AxisY.Interval * scaleFactor;
            }
            else
            {
                xStep = projectChart.ChartAreas[0].AxisX.Interval / scaleFactor;
                yStep = projectChart.ChartAreas[0].AxisY.Interval;
            }

            var xAxisSeries = projectChart.Series.First(series => series.Name.Equals("AxesX"));

            var startX = xAxisSeries.Points[0].XValue;
            var startY = xAxisSeries.Points[0].YValues[0];
            var endX = xAxisSeries.Points[1].XValue;
            var endY = xAxisSeries.Points[1].YValues[0];

            for (double i = -axisXMax * 2; i <= axisXMax * 2; i += xStep)
            {
                var gridXSeries = new Series
                {
                    Name = $"AffineGridX{i}",
                    ChartType = SeriesChartType.Line,
                    BorderWidth = 1,
                    Color = Color.Black
                };
                gridXSeries.Points.AddXY(startX, startY + i);
                gridXSeries.Points.AddXY(endX, endY + i);
                projectChart.Series.Add(gridXSeries);
            }

            var yAxisSeries = projectChart.Series.First(series => series.Name.Equals("AxesY"));

            startX = yAxisSeries.Points[0].XValue;
            startY = yAxisSeries.Points[0].YValues[0];
            endX = yAxisSeries.Points[1].XValue;
            endY = yAxisSeries.Points[1].YValues[0];

            for (double i = -axisYMax * 3; i <= axisYMax * 3; i += yStep)
            {
                var gridYSeries = new Series
                {
                    Name = $"AffineGridY{i}",
                    ChartType = SeriesChartType.Line,
                    BorderWidth = 1,
                    Color = Color.Black
                };
                gridYSeries.Points.AddXY(startX + i, startY);
                gridYSeries.Points.AddXY(endX + i, endY);
                projectChart.Series.Add(gridYSeries);
            }
        }
    }
}