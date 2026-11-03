using System.Linq;
using System.Windows.Forms.DataVisualization.Charting;

namespace Lab1.Transformations
{
    public static class Symmetry
    {
        public static void DoSymmetry(Chart projectChart, double symmetryX, double symmetryY)
        {
            var figureSeries = projectChart.Series.Where(series => series.Name.Contains("PartModel")).ToArray();

            foreach (var series in figureSeries)
            {
                foreach (var point in series.Points)
                {
                    var symmetricX = 2 * symmetryX - point.XValue;
                    var symmetricY = 2 * symmetryY - point.YValues[0];
                    point.XValue = symmetricX;
                    point.YValues[0] = symmetricY;
                }
            }
        }
    }
}