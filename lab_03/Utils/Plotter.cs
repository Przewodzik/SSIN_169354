using lab_03.Classes;
using ScottPlot;

namespace lab_03.Utils;

public static class Plotter
{
    //Kolory
    private static readonly ScottPlot.Color GridColor = ScottPlot.Color.FromHex("#d9d9d9");
    private static readonly ScottPlot.Color BaColor = ScottPlot.Color.FromHex("#cce3fd");
    private static readonly ScottPlot.Color BaDoneColor = ScottPlot.Color.FromHex("#9dc8f7");
    private static readonly ScottPlot.Color BaLineColor = ScottPlot.Color.FromHex("#257de0");
    private static readonly ScottPlot.Color BbColor = ScottPlot.Color.FromHex("#f47230");
    private static readonly ScottPlot.Color CurrentColor = ScottPlot.Color.FromHex("#191919");
    private static readonly ScottPlot.Color OdlMinColor = ScottPlot.Color.FromHex("#1757ac");
    private static readonly ScottPlot.Color OtherColor = ScottPlot.Color.FromHex("#8a8a8a");

    public static string Format(double value)
    {
        return value.ToString("0.###");
    }

    //Najbliższe czarne punkty BB dla kroku
    public static List<(int pby, int pbx)> GetNearest(int[,] BB, MatchStep step, Func<int, int, int, int, double> distance)
    {
        var nearest = new List<(int pby, int pbx)>();

        for (int pby = 0; pby < BB.GetLength(0); pby++)
        {
            for (int pbx = 0; pbx < BB.GetLength(1); pbx++)
            {
                if (BB[pby, pbx] == 1 && Math.Abs(distance(step.pay, step.pax, pby, pbx) - step.odl_min) < 1e-9)
                {
                    nearest.Add((pby, pbx));
                }
            }
        }

        return nearest;
    }

    //Rysowanie kroku miary niepodobieństwa
    public static void DrawMatching(Plot plot, int[,] BA, int[,] BB, List<MatchStep> historia, int index, Func<int, int, int, int, double> distance, string nameA, string nameB, string title)
    {
        int rows = BA.GetLength(0);
        int cols = BA.GetLength(1);

        //Siatka
        for (int r = 0; r < rows; r++)
        {
            for (int c = 0; c < cols; c++)
            {
                var cell = plot.Add.Rectangle(c - 0.5, c + 0.5, r - 0.5, r + 0.5);
                cell.FillColor = Colors.White;
                cell.LineColor = GridColor;
                cell.LineWidth = 1;
            }
        }

        //Czarne punkty BA, przejrzane ciemniejsze
        bool legendBa = true;

        for (int r = 0; r < rows; r++)
        {
            for (int c = 0; c < cols; c++)
            {
                if (BA[r, c] != 1)
                {
                    continue;
                }

                bool done = historia.Take(index).Any(s => s.pay == r && s.pax == c);
                var rect = plot.Add.Rectangle(c - 0.45, c + 0.45, r - 0.45, r + 0.45);
                rect.FillColor = done ? BaDoneColor : BaColor;
                rect.LineColor = BaLineColor;
                rect.LineWidth = 1.5f;

                if (legendBa)
                {
                    rect.LegendText = $"czarne punkty BA = {nameA}";
                    legendBa = false;
                }
            }
        }

        //Czarne punkty BB
        var bbX = new List<double>();
        var bbY = new List<double>();

        for (int r = 0; r < rows; r++)
        {
            for (int c = 0; c < cols; c++)
            {
                if (BB[r, c] == 1)
                {
                    bbX.Add(c);
                    bbY.Add(r);
                }
            }
        }

        var bbPoints = plot.Add.Markers(bbX.ToArray(), bbY.ToArray(), MarkerShape.FilledCircle, 18, BbColor);
        bbPoints.MarkerStyle.OutlineColor = Colors.White;
        bbPoints.MarkerStyle.OutlineWidth = 2;
        bbPoints.LegendText = $"czarne punkty BB = {nameB}";

        //odl_min przy przejrzanych punktach BA
        for (int k = 0; k < index; k++)
        {
            var done = historia[k];
            var text = plot.Add.Text(Format(done.odl_min), done.pax - 0.28, done.pay + 0.28);
            text.LabelFontSize = 13;
            text.LabelBold = true;
            text.LabelFontColor = OdlMinColor;
            text.LabelAlignment = Alignment.MiddleCenter;
        }

        if (index > 0)
        {
            var step = historia[index - 1];

            //Bieżący punkt BA
            var current = plot.Add.Rectangle(step.pax - 0.45, step.pax + 0.45, step.pay - 0.45, step.pay + 0.45);
            current.FillColor = Colors.Transparent;
            current.LineColor = CurrentColor;
            current.LineWidth = 3;
            current.LegendText = "bieżący punkt (pay, pax)";

            //Linie do najbliższych punktów BB
            bool legendLine = true;

            foreach (var (pby, pbx) in GetNearest(BB, step, distance))
            {
                var line = plot.Add.Line(step.pax, step.pay, pbx, pby);
                line.LineColor = CurrentColor;
                line.LineWidth = 2.5f;
                line.LinePattern = LinePattern.Dashed;

                if (legendLine)
                {
                    line.LegendText = "najbliższy punkt BB (odl_min)";
                    legendLine = false;
                }
            }

            //Odległości do wszystkich czarnych punktów BB
            for (int pby = 0; pby < rows; pby++)
            {
                for (int pbx = 0; pbx < cols; pbx++)
                {
                    if (BB[pby, pbx] != 1)
                    {
                        continue;
                    }

                    double odl_akt = distance(step.pay, step.pax, pby, pbx);
                    bool isNearest = Math.Abs(odl_akt - step.odl_min) < 1e-9;

                    var text = plot.Add.Text(Format(odl_akt), pbx + 0.28, pby - 0.3);
                    text.LabelFontSize = isNearest ? 14 : 11;
                    text.LabelBold = isNearest;
                    text.LabelFontColor = isNearest ? CurrentColor : OtherColor;
                    text.LabelAlignment = Alignment.MiddleCenter;
                }
            }
        }

        //Osie jak indeksy tablicy, wiersz 0 na górze
        var xTicks = new double[cols];
        var xLabels = new string[cols];
        var yTicks = new double[rows];
        var yLabels = new string[rows];

        for (int c = 0; c < cols; c++)
        {
            xTicks[c] = c;
            xLabels[c] = c.ToString();
        }

        for (int r = 0; r < rows; r++)
        {
            yTicks[r] = r;
            yLabels[r] = r.ToString();
        }

        plot.Axes.Bottom.SetTicks(xTicks, xLabels);
        plot.Axes.Left.SetTicks(yTicks, yLabels);
        plot.Axes.SetLimits(-0.6, cols - 0.4, rows - 0.4, -0.6);
        plot.HideGrid();

        plot.Title(title);
        plot.XLabel("kolumna (pax / pbx)");
        plot.YLabel("wiersz (pay / pby)");

        //Ta sama skala na obu osiach
        plot.Axes.Rules.Add(new ScottPlot.AxisRules.SquareZoomOut(plot.Axes.Bottom, plot.Axes.Left));
        plot.ShowLegend(Edge.Bottom);
    }
}
