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

    //Rysowanie stanu k-średnich
    public static void DrawState(Plot plot, List<double[]> samples, IterationState state, string title)
    {
        DrawGroupPoints(plot, samples, state.u, state.V.Count);

        var centersX = new double[state.V.Count];
        var centersY = new double[state.V.Count];

        for (int j = 0; j < state.V.Count; j++)
        {
            centersX[j] = state.V[j][0];
            centersY[j] = state.V[j][1];
        }

        DrawCenters(plot, centersX, centersY);
        SetupPlot(plot, title);
    }

    //Rysowanie stanu FCM
    public static void DrawFcmState(Plot plot, List<double[]> samples, FcmIterationState state, string title)
    {
        int m = state.V.GetLength(0);

        DrawGroupPoints(plot, samples, state.u, m);

        //Próbki bez grupy
        var xs = new List<double>();
        var ys = new List<double>();

        for (int s = 0; s < samples.Count; s++)
        {
            if (state.u[s] == -1)
            {
                xs.Add(samples[s][0]);
                ys.Add(samples[s][1]);
            }
        }

        if (xs.Count > 0)
        {
            var unassigned = plot.Add.ScatterPoints(xs.ToArray(), ys.ToArray());
            unassigned.Color = Colors.Gray;
            unassigned.MarkerShape = MarkerShape.OpenCircle;
            unassigned.MarkerSize = 8;
            unassigned.LegendText = $"Bez grupy ({xs.Count})";
        }

        var centersX = new double[m];
        var centersY = new double[m];

        for (int j = 0; j < m; j++)
        {
            centersX[j] = state.V[j, 0];
            centersY[j] = state.V[j, 1];
        }

        DrawCenters(plot, centersX, centersY);
        SetupPlot(plot, title);
    }

    //Próbki pokolorowane według grup
    private static void DrawGroupPoints(Plot plot, List<double[]> samples, int[] u, int m)
    {
        for (int j = 0; j < m; j++)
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
    }

    //Środki grup
    private static void DrawCenters(Plot plot, double[] centersX, double[] centersY)
    {
        var centers = plot.Add.ScatterPoints(centersX, centersY);
        centers.Color = Colors.Black;
        centers.MarkerShape = MarkerShape.Cross;
        centers.MarkerSize = 18;
        centers.MarkerLineWidth = 3;
        centers.LegendText = "Środki grup";
    }

    //Tytuł, osie i legenda
    private static void SetupPlot(Plot plot, string title)
    {
        plot.Title(title);
        plot.XLabel("x1");
        plot.YLabel("x2");
        //Ta sama skala na obu osiach
        plot.Axes.Rules.Add(new ScottPlot.AxisRules.SquareZoomOut(plot.Axes.Bottom, plot.Axes.Left));
        plot.Axes.AutoScale();
        plot.ShowLegend(Edge.Right);
    }
}
