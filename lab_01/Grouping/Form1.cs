using Grouping.Classes;
using Grouping.Utils;

namespace Grouping
{
    public partial class Form1 : Form
    {
        //Próbki
        private List<double[]> samples = [];

        //Stany po każdej iteracji k-średnich
        private List<IterationState> kMeansStates = [];

        //Stany po każdej iteracji FCM
        private List<FcmIterationState> fcmStates = [];

        //Czy wyświetlany jest wynik FCM
        private bool showingFcm = false;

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

            comboBoxAlgorithm.SelectedIndex = 0;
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

            if (comboBoxAlgorithm.SelectedIndex == 0)
            {
                kMeansStates = Algorithms.KMeans(m, iters, samples, random, distance);
                showingFcm = false;

                runDescription = $"k-średnie, {comboBoxDistance.Text}, m = {m}";
                columnCount.HeaderText = "Liczba próbek";
            }
            else
            {
                double fcmM = (double)numericUpDownFcmM.Value;
                double threshold = (double)numericUpDownThreshold.Value;

                //Przerwanie przy wartościach nieoznaczonych w U
                try
                {
                    fcmStates = Algorithms.FuzzyCMeans(iters, distance, m, samples, random, fcmM, threshold);
                }
                catch (InvalidOperationException ex)
                {
                    MessageBox.Show(ex.Message, "Fuzzy c-means", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                    return;
                }

                showingFcm = true;

                runDescription = $"FCM, {comboBoxDistance.Text}, m = {m}, fcm_m = {fcmM:0.0}";
                columnCount.HeaderText = $"Liczba próbek (U > {threshold:0.00})";
            }

            //Ustawienie suwaka
            trackBarIteration.Maximum = GetStatesCount() - 1;
            trackBarIteration.Value = 0;
            ShowIteration(0);
        }

        private int GetStatesCount()
        {
            if (showingFcm)
            {
                return fcmStates.Count;
            }

            return kMeansStates.Count;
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
            dataGridViewStats.Rows.Clear();

            if (showingFcm)
            {
                var state = fcmStates[index];
                iteration = state.iteration;

                Plotter.DrawFcmState(formsPlot.Plot, samples, state, $"{runDescription}, iteracja {iteration}");
                FillFcmStatsTable(state);
            }
            else
            {
                var state = kMeansStates[index];
                iteration = state.iteration;

                Plotter.DrawState(formsPlot.Plot, samples, state, $"{runDescription}, iteracja {iteration}");
                FillStatsTable(state);
            }

            formsPlot.Refresh();

            labelIteration.Text = $"Iteracja {iteration} / {statesCount - 1}";
            buttonPrevious.Enabled = index > 0;
            buttonNext.Enabled = index < statesCount - 1;

            //Bez zaznaczenia
            dataGridViewStats.ClearSelection();
            dataGridViewStats.CurrentCell = null;
        }

        private void FillStatsTable(IterationState state)
        {
            for (int j = 0; j < state.groupStates.Count; j++)
            {
                AddGroupRow(
                    $"Grupa {j + 1}",
                    state.V[j][0].ToString("F4"),
                    state.V[j][1].ToString("F4"),
                    state.groupStates[j],
                    GetGroupCellColor(j));
            }
        }

        private void FillFcmStatsTable(FcmIterationState state)
        {
            for (int j = 0; j < state.groupStates.Count; j++)
            {
                AddGroupRow(
                    $"Grupa {j + 1}",
                    state.V[j, 0].ToString("F4"),
                    state.V[j, 1].ToString("F4"),
                    state.groupStates[j],
                    GetGroupCellColor(j));
            }

            //Próbki bez grupy
            AddGroupRow("Bez grupy", "-", "-", state.unassignedState, Color.Gray);
        }

        private void AddGroupRow(string name, string centerX1, string centerX2, GroupState group, Color color)
        {
            int rowIndex;

            //Pusta grupa
            if (group.samplesCount == 0)
            {
                rowIndex = dataGridViewStats.Rows.Add(
                    name, centerX1, centerX2, 0, "-", "-", "-", "-");
            }
            else
            {
                rowIndex = dataGridViewStats.Rows.Add(
                    name, centerX1, centerX2, group.samplesCount,
                    group.minX1.ToString("F4"), group.maxX1.ToString("F4"),
                    group.minX2.ToString("F4"), group.maxX2.ToString("F4"));
            }

            //Kolor grupy taki jak na wykresie
            var groupCell = dataGridViewStats.Rows[rowIndex].Cells[0];
            groupCell.Style.BackColor = color;
            groupCell.Style.SelectionBackColor = color;
            groupCell.Style.ForeColor = Color.White;
            groupCell.Style.SelectionForeColor = Color.White;
        }

        private Color GetGroupCellColor(int group)
        {
            var plotColor = Plotter.GetGroupColor(group);
            return Color.FromArgb(plotColor.R, plotColor.G, plotColor.B);
        }

        private void buttonRun_Click(object sender, EventArgs e)
        {
            RunAlgorithm();
        }

        private void comboBoxAlgorithm_SelectedIndexChanged(object sender, EventArgs e)
        {
            //fcm_m i próg tylko dla FCM
            bool isFcm = comboBoxAlgorithm.SelectedIndex == 1;
            numericUpDownFcmM.Enabled = isFcm;
            numericUpDownThreshold.Enabled = isFcm;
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
