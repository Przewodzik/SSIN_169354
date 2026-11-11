using Grouping.Classes;
using Grouping.Utils;

namespace Grouping
{
    public partial class Form1 : Form
    {
        //Próbki
        private List<double[]> samples = [];

        //Stany po każdej iteracji
        private List<IterationState> states = [];

        //Opis do tytułu wykresu
        private string runDescription = "";

        public Form1()
        {
            InitializeComponent();

            //Wczytanie danych
            string path = Path.Combine(AppContext.BaseDirectory, "Data", "spiralka.csv");
            samples = Helper.LoadData(path);

            //Maksymalnie tyle grup ile próbek
            numericUpDownGroups.Maximum = samples.Count;

            comboBoxDistance.SelectedIndex = 0;
        }

        //Pierwsze uruchomienie po pokazaniu okna
        private void Form1_Shown(object sender, EventArgs e)
        {
            RunAlgorithm();
        }

        //Wybrana miara odległości
        private Func<double[], double[], double> GetSelectedDistance()
        {
            double minK = (double)numericUpDownMinkowski.Value;

            switch (comboBoxDistance.SelectedIndex)
            {
                case 0:
                    return Distance.Euclidean;
                case 1:
                    return Distance.Manhattan;
                case 2:
                    return Distance.Chebyshev;
                case 3:
                    return (pointA, pointB) => Distance.Minkowski(pointA, pointB, minK);
                default:
                    return Distance.DistanceX1;
            }
        }

        private void RunAlgorithm()
        {
            int m = (int)numericUpDownGroups.Value;
            int iters = (int)numericUpDownIterations.Value;
            var random = new Random((int)numericUpDownSeed.Value);
            var distance = GetSelectedDistance();

            states = Algorithms.KMeans(m, iters, samples, random, distance);

            runDescription = $"k-średnie, {comboBoxDistance.Text}, m = {m}";

            //Ustawienie suwaka
            trackBarIteration.Maximum = states.Count - 1;
            trackBarIteration.Value = 0;
            ShowIteration(0);
        }

        //Wyświetlenie wybranej iteracji
        private void ShowIteration(int index)
        {
            if (states.Count == 0)
            {
                return;
            }

            var state = states[index];

            //Wyczyszczenie wykresu
            formsPlot.Reset();
            Plotter.DrawState(formsPlot.Plot, samples, state, $"{runDescription}, iteracja {state.iteration}");
            formsPlot.Refresh();

            labelIteration.Text = $"Iteracja {state.iteration} / {states.Count - 1}";
            buttonPrevious.Enabled = index > 0;
            buttonNext.Enabled = index < states.Count - 1;

            FillStatsTable(state);
        }

        private void FillStatsTable(IterationState state)
        {
            dataGridViewStats.Rows.Clear();

            for (int j = 0; j < state.groupStates.Count; j++)
            {
                var group = state.groupStates[j];
                string centerX1 = state.V[j][0].ToString("F4");
                string centerX2 = state.V[j][1].ToString("F4");

                int rowIndex;

                //Pusta grupa
                if (group.samplesCount == 0)
                {
                    rowIndex = dataGridViewStats.Rows.Add(
                        $"Grupa {j + 1}", centerX1, centerX2, 0, "-", "-", "-", "-");
                }
                else
                {
                    rowIndex = dataGridViewStats.Rows.Add(
                        $"Grupa {j + 1}", centerX1, centerX2, group.samplesCount,
                        group.minX1.ToString("F4"), group.maxX1.ToString("F4"),
                        group.minX2.ToString("F4"), group.maxX2.ToString("F4"));
                }

                //Kolor grupy taki jak na wykresie
                var plotColor = Plotter.GetGroupColor(j);
                var cellColor = Color.FromArgb(plotColor.R, plotColor.G, plotColor.B);
                var groupCell = dataGridViewStats.Rows[rowIndex].Cells[0];
                groupCell.Style.BackColor = cellColor;
                groupCell.Style.SelectionBackColor = cellColor;
                groupCell.Style.ForeColor = Color.White;
                groupCell.Style.SelectionForeColor = Color.White;
            }

            //Bez zaznaczenia
            dataGridViewStats.ClearSelection();
            dataGridViewStats.CurrentCell = null;
        }

        private void buttonRun_Click(object sender, EventArgs e)
        {
            RunAlgorithm();
        }

        private void comboBoxDistance_SelectedIndexChanged(object sender, EventArgs e)
        {
            //Parametr p tylko dla Minkowskiego
            numericUpDownMinkowski.Enabled = comboBoxDistance.SelectedIndex == 3;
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
