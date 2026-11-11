using Grouping.Classes;
using ScottPlot;

namespace Grouping.Utils;

public static class Plotter
{
    //Kolory grup
    private static readonly ScottPlot.Palettes.Category10 GroupPalette = new();

    //Kształty punktów grup
    private static readonly MarkerShape[] GroupShapes =
    {
        MarkerShape.FilledCircle,
        MarkerShape.FilledSquare,
        MarkerShape.FilledTriangleUp,
        MarkerShape.FilledDiamond
    };

    public static ScottPlot.Color GetGroupColor(int group)
    {
        return GroupPalette.GetColor(group);
    }

    //Rysowanie próbek i środków grup
    public static void DrawState(Plot plot, List<double[]> samples, IterationState state, string title)
    {
        for (int j = 0; j < state.V.Count; j++)
        {
            var xs = new List<double>();
            var ys = new List<double>();

            for (int s = 0; s < samples.Count; s++)
            {
                if (state.u[s] == j)
                {
                    xs.Add(samples[s][0]);
                    ys.Add(samples[s][1]);
                }
            }

            //Pusta grupa
            if (xs.Count == 0)
            {
                continue;
            }

            var points = plot.Add.ScatterPoints(xs.ToArray(), ys.ToArray());
            points.Color = GetGroupColor(j);
            points.MarkerShape = GroupShapes[j % GroupShapes.Length];
            points.MarkerSize = 8;
            points.LegendText = $"Grupa {j + 1} ({xs.Count})";
        }

        //Środki grup
        var centersX = new double[state.V.Count];
        var centersY = new double[state.V.Count];

        for (int j = 0; j < state.V.Count; j++)
        {
            centersX[j] = state.V[j][0];
            centersY[j] = state.V[j][1];
        }

        var centers = plot.Add.ScatterPoints(centersX, centersY);
        centers.Color = Colors.Black;
        centers.MarkerShape = MarkerShape.Cross;
        centers.MarkerSize = 18;
        centers.MarkerLineWidth = 3;
        centers.LegendText = "Środki grup";

        plot.Title(title);
        plot.XLabel("x1");
        plot.YLabel("x2");
        //Ta sama skala na obu osiach
        plot.Axes.Rules.Add(new ScottPlot.AxisRules.SquareZoomOut(plot.Axes.Bottom, plot.Axes.Left));
        plot.Axes.AutoScale();
        plot.ShowLegend(Edge.Right);
    }
}
