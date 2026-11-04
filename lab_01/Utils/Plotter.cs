using ScottPlot;

namespace lab_01.Utils;

public static class Plotter
{
    private static readonly string[] GroupColors = { "#2a78d6", "#eb6834", "#1baf7a", "#eda100" };

    private static readonly MarkerShape[] GroupShapes =
    {
        MarkerShape.FilledCircle, MarkerShape.FilledSquare, MarkerShape.FilledTriangleUp, MarkerShape.FilledDiamond
    };

    public static void SaveGroups(List<double[]> samples, int[] u, List<double[]> V, string title, string filePath)
    {
        var plot = new Plot();

        for (int j = 0; j < V.Count; j++)
        {
            var xs = new List<double>();
            var ys = new List<double>();

            for (int s = 0; s < samples.Count; s++)
            {
                if (u[s] == j)
                {
                    xs.Add(samples[s][0]);
                    ys.Add(samples[s][1]);
                }
            }

            var points = plot.Add.ScatterPoints(xs.ToArray(), ys.ToArray());
            points.Color = Color.FromHex(GroupColors[j % GroupColors.Length]);
            points.MarkerShape = GroupShapes[j % GroupShapes.Length];
            points.MarkerSize = 9;
            points.LegendText = $"Grupa {j} ({xs.Count} próbek)";
        }

        var centersX = new double[V.Count];
        var centersY = new double[V.Count];
        for (int j = 0; j < V.Count; j++)
        {
            centersX[j] = V[j][0];
            centersY[j] = V[j][1];
        }

        var centers = plot.Add.ScatterPoints(centersX, centersY);
        centers.Color = Color.FromHex("#1a1a19");
        centers.MarkerShape = MarkerShape.Cross;
        centers.MarkerSize = 18;
        centers.MarkerLineWidth = 3;
        centers.LegendText = "Środki grup";

        plot.Title(title);
        plot.XLabel("x1");
        plot.YLabel("x2");
        plot.Axes.SquareUnits();     
        plot.ShowLegend(Edge.Right);

        plot.SavePng(filePath, 800, 600);
    }
}
