using lab_02.Classes;
using lab_02.Utils;

namespace lab_02
{
    public partial class Form1 : Form
    {
        //Stany po każdej iteracji
        private List<OnePlusOneState> onePlusOneStates = [];
        private List<PsoState> psoStates = [];
        private List<MuPlusLambdaState> muPlusLambdaStates = [];

        //Wyświetlany algorytm (0 - 1+1, 1 - PSO, 2 - µ+λ)
        private int shownAlgorithm = -1;

        //Opis do tytułu wykresu
        private string runDescription = "";

        //Zakres zmienności z uruchomienia
        private double[] rangeMin = [0, 0];
        private double[] rangeMax = [100, 100];

        //Osie 2D wspólne dla całego przebiegu
        private ScottPlot.AxisLimits limits2d;

        //Wyróżnienie wiersza w tabeli
        private static readonly Color HighlightColor = Color.FromArgb(204, 227, 253);
        private readonly Font boldFont;

        public Form1()
        {
            InitializeComponent();

            boldFont = new Font(dataGridViewData.DefaultCellStyle.Font ?? Font, FontStyle.Bold);
            comboBoxAlgorithm.SelectedIndex = 0;
        }

        //Pierwsze uruchomienie po pokazaniu okna
        private void Form1_Shown(object sender, EventArgs e)
        {
            RunAlgorithm();
        }

        private void RunAlgorithm()
        {
            var random = new Random((int)numericUpDownSeed.Value);

            switch (comboBoxAlgorithm.SelectedIndex)
            {
                case 0:
                {
                    double rozrzut = (double)numericUpDownRozrzut.Value;
                    double wspPrzyrostu = (double)numericUpDownWspPrzyrostu.Value;
                    int lIteracji = (int)numericUpDownLIteracji.Value;
                    double zakresOd = (double)numericUpDownZakresOd.Value;
                    double zakresDo = (double)numericUpDownZakresDo.Value;

                    if (zakresOd >= zakresDo)
                    {
                        MessageBox.Show("Początek zakresu musi być mniejszy od końca.", "1+1", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                        return;
                    }

                    onePlusOneStates = Algorithms.OnePlusOne(rozrzut, wspPrzyrostu, lIteracji, zakresOd, zakresDo, random);
                    rangeMin = [zakresOd];
                    rangeMax = [zakresDo];

                    runDescription = $"1+1, rozrzut pocz. = {rozrzut:0.##}, wsp_przyrostu = {wspPrzyrostu:0.##}";
                    SetColumns("Iteracja", "x", "y", "rozrzut");
                    break;
                }
                case 1:
                {
                    int N = (int)numericUpDownN.Value;
                    double rInercji = (double)numericUpDownRInercji.Value;
                    double rGlob = (double)numericUpDownRGlob.Value;
                    double rLok = (double)numericUpDownRLok.Value;
                    int iteracje = (int)numericUpDownPsoIteracje.Value;
                    double[] xMin = [(double)numericUpDownX1Min.Value, (double)numericUpDownX2Min.Value];
                    double[] xMax = [(double)numericUpDownX1Max.Value, (double)numericUpDownX2Max.Value];

                    if (xMin[0] >= xMax[0] || xMin[1] >= xMax[1])
                    {
                        MessageBox.Show("x_min musi być mniejsze od x_max.", "PSO", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                        return;
                    }

                    psoStates = Algorithms.PSO(N, rInercji, rGlob, rLok, xMin, xMax, iteracje, random);
                    rangeMin = xMin;
                    rangeMax = xMax;
                    limits2d = Plotter.GetLimits(psoStates.Select(s => s.X), xMin, xMax);

                    runDescription = $"PSO, N = {N}, r_inercji = {rInercji:0.##}, r_glob = {rGlob:0.##}, r_lok = {rLok:0.##}";
                    SetColumns("Osobnik", "x1", "x2", "F(x1, x2)");
                    break;
                }
                default:
                {
                    int mu = (int)numericUpDownMu.Value;
                    int lambda = (int)numericUpDownLambda.Value;
                    int turniejRozmiar = (int)numericUpDownTurniej.Value;
                    double mutacjaPoziom = (double)numericUpDownMutacja.Value;
                    int iteracje = (int)numericUpDownMplIteracje.Value;

                    muPlusLambdaStates = Algorithms.MuPlusLambda(mu, lambda, iteracje, turniejRozmiar, mutacjaPoziom, random);
                    rangeMin = [0, 0];
                    rangeMax = [100, 100];
                    limits2d = Plotter.GetLimits(muPlusLambdaStates.Select(s => s.pula_rodzicielska), rangeMin, rangeMax);

                    runDescription = $"µ+λ, µ = {mu}, λ = {lambda}, turniej_rozmiar = {turniejRozmiar}, mutacja_poziom = {mutacjaPoziom:0.##}";
                    SetColumns("Osobnik", "x1", "x2", "F(x1, x2)");
                    break;
                }
            }

            shownAlgorithm = comboBoxAlgorithm.SelectedIndex;

            //Ustawienie suwaka
            trackBarIteration.Maximum = GetStatesCount() - 1;
            trackBarIteration.Value = 0;
            ShowIteration(0);
        }

        private int GetStatesCount()
        {
            switch (shownAlgorithm)
            {
                case 0:
                    return onePlusOneStates.Count;
                case 1:
                    return psoStates.Count;
                case 2:
                    return muPlusLambdaStates.Count;
                default:
                    return 0;
            }
        }

        //Wyświetlenie wybranej iteracji
        private void ShowIteration(int index)
        {
            int statesCount = GetStatesCount();

            if (statesCount == 0)
            {
                return;
            }

            int iteration;

            //Wyczyszczenie wykresu i tabeli
            formsPlot.Reset();
            dataGridViewData.Rows.Clear();

            switch (shownAlgorithm)
            {
                case 0:
                {
                    iteration = onePlusOneStates[index].iteration;
                    Plotter.DrawOnePlusOne(formsPlot.Plot, onePlusOneStates, index, rangeMin[0], rangeMax[0], $"{runDescription}, iteracja {iteration}");
                    FillOnePlusOneTable(index);
                    break;
                }
                case 1:
                {
                    var state = psoStates[index];
                    iteration = state.iteration;
                    Plotter.DrawPso(formsPlot.Plot, state, rangeMin, rangeMax, limits2d, $"{runDescription}, iteracja {iteration}");
                    FillPsoTable(state);
                    break;
                }
                default:
                {
                    var state = muPlusLambdaStates[index];
                    iteration = state.iteration;
                    Plotter.DrawMuPlusLambda(formsPlot.Plot, state, limits2d, $"{runDescription}, iteracja {iteration}");
                    FillMuPlusLambdaTable(state);
                    break;
                }
            }

            formsPlot.Refresh();

            labelIteration.Text = $"Iteracja {iteration} / {statesCount - 1}";
            buttonPrevious.Enabled = index > 0;
            buttonNext.Enabled = index < statesCount - 1;

            //Bez zaznaczenia
            dataGridViewData.ClearSelection();
            dataGridViewData.CurrentCell = null;
        }

        //Kolumny tabeli dla algorytmu
        private void SetColumns(params string[] headers)
        {
            dataGridViewData.Rows.Clear();
            dataGridViewData.Columns.Clear();

            foreach (var header in headers)
            {
                dataGridViewData.Columns.Add(new DataGridViewTextBoxColumn
                {
                    HeaderText = header,
                    SortMode = DataGridViewColumnSortMode.NotSortable
                });
            }
        }

        //1+1: wszystkie iteracje do bieżącej
        private void FillOnePlusOneTable(int index)
        {
            for (int k = 0; k <= index; k++)
            {
                var state = onePlusOneStates[k];
                dataGridViewData.Rows.Add(state.iteration, state.x.ToString("F4"), state.y.ToString("F6"), state.rozrzut.ToString("F4"));
            }

            //Bieżąca iteracja na dole i widoczna
            HighlightRow(index);
            dataGridViewData.FirstDisplayedScrollingRowIndex = index;
        }

        //PSO: x_glob i wszystkie osobniki
        private void FillPsoTable(PsoState state)
        {
            int globRow = dataGridViewData.Rows.Add("x_glob", state.x_glob[0].ToString("F4"), state.x_glob[1].ToString("F4"), state.ocena_x_glob.ToString("F6"));
            HighlightRow(globRow);

            for (int j = 0; j < state.oceny.Length; j++)
            {
                dataGridViewData.Rows.Add(j + 1, state.X[j, 0].ToString("F4"), state.X[j, 1].ToString("F4"), state.oceny[j].ToString("F6"));
            }
        }

        //µ+λ: pula rodzicielska, najlepszy wyróżniony
        private void FillMuPlusLambdaTable(MuPlusLambdaState state)
        {
            for (int j = 0; j < state.oceny.Length; j++)
            {
                dataGridViewData.Rows.Add(j + 1, state.pula_rodzicielska[j, 0].ToString("F4"), state.pula_rodzicielska[j, 1].ToString("F4"), state.oceny[j].ToString("F6"));
            }

            HighlightRow(state.najlepszy_osobnik);
        }

        private void HighlightRow(int rowIndex)
        {
            var style = dataGridViewData.Rows[rowIndex].DefaultCellStyle;
            style.BackColor = HighlightColor;
            style.SelectionBackColor = HighlightColor;
            style.Font = boldFont;
        }

        private void buttonRun_Click(object sender, EventArgs e)
        {
            RunAlgorithm();
        }

        private void comboBoxAlgorithm_SelectedIndexChanged(object sender, EventArgs e)
        {
            //Parametry tylko wybranego algorytmu
            int algorithm = comboBoxAlgorithm.SelectedIndex;
            panelOnePlusOne.Visible = algorithm == 0;
            panelPso.Visible = algorithm == 1;
            panelMuPlusLambda.Visible = algorithm == 2;

            //Ziarno i przycisk pod widocznym panelem
            var panel = algorithm == 0 ? panelOnePlusOne : algorithm == 1 ? panelPso : panelMuPlusLambda;
            labelSeed.Top = panel.Bottom + 12;
            numericUpDownSeed.Top = labelSeed.Top + 20;
            buttonRun.Top = numericUpDownSeed.Top + 40;
        }

        private void numericUpDownMu_ValueChanged(object sender, EventArgs e)
        {
            //Turniej bez powtórzeń: najwyżej µ osobników
            numericUpDownTurniej.Maximum = numericUpDownMu.Value;
        }

        private void trackBarIteration_ValueChanged(object sender, EventArgs e)
        {
            ShowIteration(trackBarIteration.Value);
        }

        private void buttonPrevious_Click(object sender, EventArgs e)
        {
            if (trackBarIteration.Value > 0)
            {
                trackBarIteration.Value--;
            }
        }

        private void buttonNext_Click(object sender, EventArgs e)
        {
            if (trackBarIteration.Value < trackBarIteration.Maximum)
            {
                trackBarIteration.Value++;
            }
        }
    }
}
