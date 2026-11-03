using System;
using System.Linq;
using System.Windows.Forms.DataVisualization.Charting;

namespace Lab1.Transformations
{
    public static class Scaling
    {
        public static void DoScaling(Chart projectChart, double scaleX, double scaleY)
        {
            var figureSeries = projectChart.Series.Where(series => series.Name.Contains("PartModel")).ToArray();

            var centreModelX = figureSeries.SelectMany(series => series.Points).Average(point => point.XValue);
            var centreModelY = figureSeries.SelectMany(series => series.Points).Average(point => point.YValues[0]);

            if (scaleX < 0)
            {
                scaleX = 1 / Math.Abs(scaleX);
            }

            if (scaleY < 0)
            {
                scaleY = 1 / Math.Abs(scaleY);
            }

            foreach (var series in figureSeries)
            {
                foreach (var point in series.Points)
                {
                    var resultX = (point.XValue - centreModelX) * scaleX + centreModelX;
                    var resultY = (point.YValues[0] - centreModelY) * scaleY + centreModelY;

                    point.XValue = resultX;
                    point.YValues[0] = resultY;
                }
            }
        }
    }
}