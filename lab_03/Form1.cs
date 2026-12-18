using lab_03.Classes;
using lab_03.Utils;

namespace lab_03
{
    public partial class Form1 : Form
    {
        //Bitmapa testowa i metryka z ustawień
        private int[,] tst = SampleData.znaki_tst[0];
        private string tstName = "";
        private Func<int, int, int, int, double> distance = Distance.Euclidean;
        private string distanceName = "";

        //Bitmapy i kroki wizualizacji
        private int[,] BA = SampleData.znaki_tst[0];
        private int[,] BB = SampleData.znaki_wz[0];
        private string nameA = "";
        private string nameB = "";
        private List<MatchStep> historia = [];

        //Wyróżnienie wiersza w tabeli
        private static readonly Color HighlightColor = Color.FromArgb(204, 227, 253);
        private readonly Font boldFont;

        private bool initialized;

        public Form1()
        {
            InitializeComponent();

            boldFont = new Font(dataGridViewSteps.DefaultCellStyle.Font ?? Font, FontStyle.Bold);

            SetColumns(dataGridViewResults, "Wzorzec", "niep.(tst, wz)", "niep.(wz, tst)", "obustronna");
            SetColumns(dataGridViewSteps, "Krok", "(pay, pax)", "najbliższy (pby, pbx)", "odl_min", "miara");

            comboBoxTest.SelectedIndex = 0;
            comboBoxMetric.SelectedIndex = 0;
            comboBoxPattern.SelectedIndex = 0;
            comboBoxDirection.SelectedIndex = 0;
        }

        //Pierwsze liczenie po pokazaniu okna
        private void Form1_Shown(object sender, EventArgs e)
        {
            initialized = true;
            Calculate();
        }

        private void Calculate()
        {
            if (!initialized)
            {
                return;
            }

            //Bitmapa testowa
            int test = comboBoxTest.SelectedIndex;

            if (test == 3)
            {
                tst = SampleData.ShiftLeft(SampleData.znaki_tst[0]);
                tstName = "tst{1} w lewo";
            }
            else
            {
                tst = SampleData.znaki_tst[test];
                tstName = $"tst{{{test + 1}}}";
            }

            //Metryka
            switch (comboBoxMetric.SelectedIndex)
            {
                case 0:
                    distance = Distance.Euclidean;
                    distanceName = "Euklidesowa";
                    break;
                case 1:
                    distance = Distance.Manhattan;
                    distanceName = "Manhattan";
                    break;
                default:
                    distance = Distance.Chebyshev;
                    distanceName = "Czebyszewa";
                    break;
            }

            FillResults();
            CalculateSteps();
        }

        //Tabela wyników dla wszystkich wzorców
        private void FillResults()
        {
            dataGridViewResults.Rows.Clear();

            int best = 0;
            double bestValue = double.NegativeInfinity;

            for (int k = 0; k < SampleData.znaki_wz.Length; k++)
            {
                var wz = SampleData.znaki_wz[k];
                double tstWz = Algorithm.miara_niepodobienstwa(tst, wz, distance);
                double wzTst = Algorithm.miara_niepodobienstwa(wz, tst, distance);
                double obustronna = Algorithm.miara_podobienstwa_obustronnego(tst, wz, distance);

                dataGridViewResults.Rows.Add($"wz{{{k + 1}}}", Plotter.Format(tstWz), Plotter.Format(wzTst), Plotter.Format(obustronna));

                //Najwyższa miara podobieństwa
                if (obustronna > bestValue)
                {
                    bestValue = obustronna;
                    best = k;
                }
            }

            HighlightRow(dataGridViewResults, best);
            dataGridViewResults.ClearSelection();
            dataGridViewResults.CurrentCell = null;
        }

        //Kroki dla wybranego wzorca i kierunku
        private void CalculateSteps()
        {
            if (!initialized)
            {
                return;
            }

            int k = comboBoxPattern.SelectedIndex;
            string wzName = $"wz{{{k + 1}}}";

            if (comboBoxDirection.SelectedIndex == 0)
            {
                BA = tst;
                BB = SampleData.znaki_wz[k];
                nameA = tstName;
                nameB = wzName;
            }
            else
            {
                BA = SampleData.znaki_wz[k];
                BB = tst;
                nameA = wzName;
                nameB = tstName;
            }

            historia = [];
            Algorithm.miara_niepodobienstwa(BA, BB, distance, historia);

            labelSteps.Text = $"Kroki miara_niepodobienstwa({nameA}, {nameB})";

            //Ustawienie suwaka
            trackBarStep.Value = 0;
            trackBarStep.Maximum = historia.Count;
            ShowStep(0);
        }

        //Wyświetlenie wybranego kroku
        private void ShowStep(int index)
        {
            string title;

            if (index == 0)
            {
                title = $"miara_niepodobienstwa({nameA}, {nameB}), {distanceName}: start, miara = 0";
            }
            else
            {
                var step = historia[index - 1];
                title = $"miara_niepodobienstwa({nameA}, {nameB}), {distanceName}: punkt ({step.pay}, {step.pax}), odl_min = {Plotter.Format(step.odl_min)}, miara = {Plotter.Format(step.miara)}";
            }

            formsPlot.Reset();
            Plotter.DrawMatching(formsPlot.Plot, BA, BB, historia, index, distance, nameA, nameB, title);
            formsPlot.Refresh();

            //Tabela kroków do bieżącego
            dataGridViewSteps.Rows.Clear();

            for (int k = 0; k < index; k++)
            {
                var step = historia[k];
                var nearest = Plotter.GetNearest(BB, step, distance).Select(p => $"({p.pby}, {p.pbx})");

                dataGridViewSteps.Rows.Add(k + 1, $"({step.pay}, {step.pax})", string.Join(" ", nearest), Plotter.Format(step.odl_min), Plotter.Format(step.miara));
            }

            if (index > 0)
            {
                HighlightRow(dataGridViewSteps, index - 1);
                dataGridViewSteps.FirstDisplayedScrollingRowIndex = index - 1;
            }

            labelStep.Text = $"Krok {index} / {historia.Count}";
            buttonPrevious.Enabled = index > 0;
            buttonNext.Enabled = index < historia.Count;

            //Bez zaznaczenia
            dataGridViewSteps.ClearSelection();
            dataGridViewSteps.CurrentCell = null;
        }

        private void SetColumns(DataGridView grid, params string[] headers)
        {
            grid.Rows.Clear();
            grid.Columns.Clear();

            foreach (var header in headers)
            {
                grid.Columns.Add(new DataGridViewTextBoxColumn
                {
                    HeaderText = header,
                    SortMode = DataGridViewColumnSortMode.NotSortable
                });
            }
        }

        private void HighlightRow(DataGridView grid, int rowIndex)
        {
            var style = grid.Rows[rowIndex].DefaultCellStyle;
            style.BackColor = HighlightColor;
            style.SelectionBackColor = HighlightColor;
            style.SelectionForeColor = grid.DefaultCellStyle.ForeColor;
            style.Font = boldFont;
        }

        private void comboBoxTest_SelectedIndexChanged(object sender, EventArgs e)
        {
            Calculate();
        }

        private void comboBoxMetric_SelectedIndexChanged(object sender, EventArgs e)
        {
            Calculate();
        }

        private void comboBoxPattern_SelectedIndexChanged(object sender, EventArgs e)
        {
            CalculateSteps();
        }

        private void comboBoxDirection_SelectedIndexChanged(object sender, EventArgs e)
        {
            CalculateSteps();
        }

        //Kliknięcie wzorca w tabeli wyników
        private void dataGridViewResults_CellClick(object sender, DataGridViewCellEventArgs e)
        {
            if (e.RowIndex >= 0)
            {
                comboBoxPattern.SelectedIndex = e.RowIndex;
            }
        }

        private void trackBarStep_ValueChanged(object sender, EventArgs e)
        {
            ShowStep(trackBarStep.Value);
        }

        private void buttonPrevious_Click(object sender, EventArgs e)
        {
            if (trackBarStep.Value > 0)
            {
                trackBarStep.Value--;
            }
        }

        private void buttonNext_Click(object sender, EventArgs e)
        {
            if (trackBarStep.Value < trackBarStep.Maximum)
            {
                trackBarStep.Value++;
            }
        }
    }
}
