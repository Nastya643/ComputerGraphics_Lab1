using System.Drawing;
using System.Linq;
using System.Windows.Forms.DataVisualization.Charting;

namespace Lab1.Transformations
{
    public static class Projective
    {
        private static (double, double) UseProjective(double x, double y, double xx, double xy, double yx,
            double yy, double ox, double oy, double wX, double wY, double wO)
        {
            var divisor = wO + wX * x + wY * y;

            var newX = (ox * wO + xx * wX * x + yx * wY * y) / divisor;
            var newY = (oy * wO + xy * wX * x + yy * wY * y) / divisor;

            return (newX, newY);
        }

        public static void DoProjective(Chart projectChart, double xx, double xy, double yx, double yy,
            double ox, double oy, double wX, double wY, double wO)
        {
            projectChart.ChartAreas[0].AxisX.MajorGrid.Enabled = false;
            projectChart.ChartAreas[0].AxisY.MajorGrid.Enabled = false;

            projectChart.ChartAreas[0].AxisX.Minimum = 0;
            projectChart.ChartAreas[0].AxisX.Maximum = xx;
            projectChart.ChartAreas[0].AxisX.Interval = 10;

            projectChart.ChartAreas[0].AxisY.Minimum = 0;
            projectChart.ChartAreas[0].AxisY.Maximum = yy;
            projectChart.ChartAreas[0].AxisY.Interval = 10;

            var figureSeries = projectChart.Series.Where(series => series.Name.Contains("PartModel")).ToArray();

            foreach (var series in figureSeries)
            {
                foreach (var point in series.Points)
                {
                    var (newX, newY) =
                        UseProjective(point.XValue, point.YValues[0], xx, xy, yx, yy, ox, oy, wX, wY, wO);

                    point.XValue = newX;
                    point.YValues[0] = newY;
                }
            }

            var axisSeriesX = projectChart.Series.First(series => series.Name.Contains("AxesX"));
            axisSeriesX.Points[0].XValue = ox;
            axisSeriesX.Points[0].YValues[0] = oy;

            var (newXAxesX, newYAxesX) =
                UseProjective(axisSeriesX.Points[1].XValue, axisSeriesX.Points[1].YValues[0], xx, xy, yx, yy, ox, oy,
                    wX, wY, wO);

            var divideX = xx / newXAxesX;
            axisSeriesX.Points[1].XValue = newXAxesX * divideX;
            axisSeriesX.Points[1].YValues[0] = newYAxesX * divideX;

            var axisSeriesY = projectChart.Series.First(series => series.Name.Contains("AxesY"));
            axisSeriesY.Points[0].XValue = ox;
            axisSeriesY.Points[0].YValues[0] = oy;

            var (newXAxesY, newYAxesY) =
                UseProjective(axisSeriesY.Points[1].XValue, axisSeriesY.Points[1].YValues[0], xx, xy, yx, yy, ox, oy,
                    wX, wY, wO);

            var divideY = yy / newYAxesY;
            axisSeriesY.Points[1].XValue = newXAxesY * divideY;
            axisSeriesY.Points[1].YValues[0] = newYAxesY * divideY;

            DrawGrid(projectChart, xx, xy, yx, yy, ox, oy, wX, wY, wO);
        }


        private static void DrawGrid(Chart projectChart, double xx, double xy, double yx, double yy,
            double ox, double oy, double wx, double wy, double wo)
        {
            var gridSeries = projectChart.Series.Where(series => series.Name.Contains("ProjectiveGrid")).ToArray();

            foreach (var series in gridSeries)
            {
                projectChart.Series.Remove(series);
            }

            var axisXMax = (int)projectChart.ChartAreas[0].AxisX.Maximum;
            var axisYMax = (int)projectChart.ChartAreas[0].AxisY.Maximum;

            var xStep = projectChart.ChartAreas[0].AxisX.Interval;
            var yStep = projectChart.ChartAreas[0].AxisY.Interval;

            var xAxisSeries = projectChart.Series.First(series => series.Name.Contains("AxesX"));
            var xAxisX = xAxisSeries.Points[1].XValue;
            var xAxisY = xAxisSeries.Points[1].YValues[0];

            for (double i = 0; i <= axisYMax; i += yStep)
            {
                var projectiveGridX = new Series
                {
                    Name = $"ProjectiveGridX{i}",
                    ChartType = SeriesChartType.Line,
                    BorderWidth = 1,
                    Color = Color.Black
                };
                var (newX, newY) = UseProjective(0, i, xx, xy, yx, yy, ox, oy, wx, wy,
                    wo);

                projectiveGridX.Points.AddXY(newX, newY);
                projectiveGridX.Points.AddXY(xAxisX, xAxisY);
                projectChart.Series.Add(projectiveGridX);
            }

            var yAxisSeries = projectChart.Series.First(series => series.Name.Contains("AxesY"));
            var yAxisX = yAxisSeries.Points[1].XValue;
            var yAxisY = yAxisSeries.Points[1].YValues[0];

            for (double i = 0; i <= axisXMax; i += xStep)
            {
                var projectiveGridY = new Series
                {
                    Name = $"ProjectiveGridY{i}",
                    ChartType = SeriesChartType.Line,
                    BorderWidth = 1,
                    Color = Color.Black
                };
                var (newX, newY) = UseProjective(i, 0, xx, xy, yx, yy, ox, oy, wx, wy,
                    wo);

                projectiveGridY.Points.AddXY(newX, newY);
                projectiveGridY.Points.AddXY(yAxisX, yAxisY);
                projectChart.Series.Add(projectiveGridY);
            }
        }
    }
}