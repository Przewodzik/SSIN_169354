using lab_02.Classes;
using ScottPlot;

namespace lab_02.Utils;

public static class Plotter
{
    //Kolory serii
    private static readonly ScottPlot.Color LineColor = ScottPlot.Color.FromHex("#257de0");
    private static readonly ScottPlot.Color PointColor = ScottPlot.Color.FromHex("#f47230");
    private static readonly ScottPlot.Color TrailColor = ScottPlot.Color.FromHex("#9c9c9c");
    private static readonly ScottPlot.Color BestColor = ScottPlot.Color.FromHex("#191919");

    //Skala mapy F: jasny = niskie F, ciemny = wysokie F
    private static readonly ScottPlot.Color[] MapRamp =
    {
        ScottPlot.Color.FromHex("#cce3fd"),
        ScottPlot.Color.FromHex("#9dc8f7"),
        ScottPlot.Color.FromHex("#6aabf1"),
        ScottPlot.Color.FromHex("#338ced"),
        ScottPlot.Color.FromHex("#2370cd"),
        ScottPlot.Color.FromHex("#1757ac"),
        ScottPlot.Color.FromHex("#0e3d7e")
    };

    //Funkcja przystosowania 1+1
    private static double FunctionOneD(double x)
    {
        return Math.Sin(x / 10) * Math.Sin(x / 200);
    }

    //Rysowanie stanu 1+1
    public static void DrawOnePlusOne(Plot plot, List<OnePlusOneState> states, int index, double zakresOd, double zakresDo, string title)
    {
        //Funkcja na całym przedziale
        int n = 1000;
        var xs = new double[n + 1];
        var ys = new double[n + 1];

        for (int k = 0; k <= n; k++)
        {
            xs[k] = zakresOd + k * (zakresDo - zakresOd) / n;
            ys[k] = FunctionOneD(xs[k]);
        }

        var line = plot.Add.ScatterLine(xs, ys, LineColor);
        line.LineWidth = 2;
        line.LegendText = "f(x) = sin(x/10)·sin(x/200)";

        //Poprzednie położenia x
        if (index > 0)
        {
            var trailX = new double[index];
            var trailY = new double[index];

            for (int k = 0; k < index; k++)
            {
                trailX[k] = states[k].x;
                trailY[k] = states[k].y;
            }

            var trail = plot.Add.Markers(trailX, trailY, MarkerShape.FilledCircle, 7, TrailColor);
            trail.LegendText = "poprzednie x";
        }

        //Bieżące x
        var state = states[index];
        var current = plot.Add.Markers(new[] { state.x }, new[] { state.y }, MarkerShape.FilledCircle, 13, PointColor);
        current.MarkerStyle.OutlineColor = Colors.White;
        current.MarkerStyle.OutlineWidth = 2;
        current.LegendText = "x (bieżące)";

        plot.Title(title);
        plot.XLabel("x");
        plot.YLabel("f(x)");

        //Stałe osie dla całego przebiegu
        double yMin = ys.Min(), yMax = ys.Max();
        double marginX = (zakresDo - zakresOd) * 0.02, marginY = (yMax - yMin) * 0.08;
        plot.Axes.SetLimits(zakresOd - marginX, zakresDo + marginX, yMin - marginY, yMax + marginY);

        plot.ShowLegend(Edge.Bottom);
    }

    //Rysowanie stanu PSO
    public static void DrawPso(Plot plot, PsoState state, double[] xMin, double[] xMax, AxisLimits limits, string title)
    {
        DrawFunctionMap(plot, xMin[0], xMax[0], xMin[1], xMax[1]);
        DrawPopulation(plot, state.X, "Osobniki");
        DrawBest(plot, state.x_glob[0], state.x_glob[1], "x_glob");
        Setup2D(plot, title, limits);
    }

    //Rysowanie stanu µ+λ
    public static void DrawMuPlusLambda(Plot plot, MuPlusLambdaState state, AxisLimits limits, string title)
    {
        DrawFunctionMap(plot, 0, 100, 0, 100);
        DrawPopulation(plot, state.pula_rodzicielska, "Pula rodzicielska");

        int best = state.najlepszy_osobnik;
        DrawBest(plot, state.pula_rodzicielska[best, 0], state.pula_rodzicielska[best, 1], "Najlepszy osobnik");
        Setup2D(plot, title, limits);
    }

    //Wspólne osie dla całego przebiegu 2D (przedział + wszystkie punkty)
    public static AxisLimits GetLimits(IEnumerable<double[,]> populations, double[] xMin, double[] xMax)
    {
        double left = xMin[0], right = xMax[0], bottom = xMin[1], top = xMax[1];

        foreach (var population in populations)
        {
            for (int j = 0; j < population.GetLength(0); j++)
            {
                left = Math.Min(left, population[j, 0]);
                right = Math.Max(right, population[j, 0]);
                bottom = Math.Min(bottom, population[j, 1]);
                top = Math.Max(top, population[j, 1]);
            }
        }

        double marginX = (right - left) * 0.03, marginY = (top - bottom) * 0.03;
        return new AxisLimits(left - marginX, right + marginX, bottom - marginY, top + marginY);
    }

    //Mapa F(x1, x2) z poziomicami
    private static void DrawFunctionMap(Plot plot, double x1Min, double x1Max, double x2Min, double x2Max)
    {
        int n = 200;
        double cellW = (x1Max - x1Min) / n, cellH = (x2Max - x2Min) / n;
        var intensities = new double[n, n];

        //Wiersz = x2, kolumna = x1, wartość w środku komórki
        for (int r = 0; r < n; r++)
        {
            for (int c = 0; c < n; c++)
            {
                intensities[r, c] = Helper.FunctionF(x1Min + (c + 0.5) * cellW, x2Min + (r + 0.5) * cellH);
            }
        }

        var heatmap = plot.Add.Heatmap(intensities);
        heatmap.Rectangle = new CoordinateRect(x1Min, x1Max, x2Min, x2Max);
        heatmap.FlipVertically = true;
        heatmap.Colormap = new ScottPlot.Colormaps.CustomInterpolated(MapRamp);

        var colorBar = plot.Add.ColorBar(heatmap, Edge.Right);
        colorBar.Label = "F(x1, x2)";

        //Poziomice
        int m = 41;
        var grid = new Coordinates3d[m, m];

        for (int r = 0; r < m; r++)
        {
            for (int c = 0; c < m; c++)
            {
                double x1 = x1Min + c * (x1Max - x1Min) / (m - 1);
                double x2 = x2Min + r * (x2Max - x2Min) / (m - 1);
                grid[r, c] = new Coordinates3d(x1, x2, Helper.FunctionF(x1, x2));
            }
        }

        var contours = plot.Add.ContourLines(grid, 10);
        contours.LineColor = Colors.White.WithAlpha(0.55);
        contours.LineWidth = 1;
        contours.LabelStyle.IsVisible = false;
    }

    //Punkty populacji
    private static void DrawPopulation(Plot plot, double[,] population, string legend)
    {
        int count = population.GetLength(0);
        var xs = new double[count];
        var ys = new double[count];

        for (int j = 0; j < count; j++)
        {
            xs[j] = population[j, 0];
            ys[j] = population[j, 1];
        }

        var points = plot.Add.Markers(xs, ys, MarkerShape.FilledCircle, 11, PointColor);
        points.MarkerStyle.OutlineColor = Colors.White;
        points.MarkerStyle.OutlineWidth = 2;
        points.LegendText = legend;
    }

    //Wyróżniony punkt (x_glob / najlepszy osobnik)
    private static void DrawBest(Plot plot, double x1, double x2, string legend)
    {
        var best = plot.Add.Markers(new[] { x1 }, new[] { x2 }, MarkerShape.Cross, 18, BestColor);
        best.MarkerStyle.LineWidth = 3;
        best.LegendText = legend;
    }

    //Tytuł, osie i legenda dla 2D
    private static void Setup2D(Plot plot, string title, AxisLimits limits)
    {
        plot.Title(title);
        plot.XLabel("x1");
        plot.YLabel("x2");
        plot.Axes.SetLimits(limits);

        //Ta sama skala na obu osiach
        plot.Axes.Rules.Add(new ScottPlot.AxisRules.SquareZoomOut(plot.Axes.Bottom, plot.Axes.Left));
        plot.ShowLegend(Edge.Bottom);
    }
}
