namespace lab_02
{
    partial class Form1
    {
        /// <summary>
        ///  Required designer variable.
        /// </summary>
        private System.ComponentModel.IContainer components = null;

        /// <summary>
        ///  Clean up any resources being used.
        /// </summary>
        /// <param name="disposing">true if managed resources should be disposed; otherwise, false.</param>
        protected override void Dispose(bool disposing)
        {
            if (disposing && (components != null))
            {
                components.Dispose();
            }
            base.Dispose(disposing);
        }

        #region Windows Form Designer generated code

        /// <summary>
        ///  Required method for Designer support - do not modify
        ///  the contents of this method with the code editor.
        /// </summary>
        private void InitializeComponent()
        {
            DataGridViewCellStyle dataGridViewDataCellStyle = new DataGridViewCellStyle();
            panelSettings = new Panel();
            buttonRun = new Button();
            numericUpDownSeed = new NumericUpDown();
            labelSeed = new Label();
            panelMuPlusLambda = new Panel();
            numericUpDownMplIteracje = new NumericUpDown();
            labelMplIteracje = new Label();
            numericUpDownMutacja = new NumericUpDown();
            labelMutacja = new Label();
            numericUpDownTurniej = new NumericUpDown();
            labelTurniej = new Label();
            numericUpDownLambda = new NumericUpDown();
            labelLambda = new Label();
            numericUpDownMu = new NumericUpDown();
            labelMu = new Label();
            panelPso = new Panel();
            numericUpDownPsoIteracje = new NumericUpDown();
            labelPsoIteracje = new Label();
            numericUpDownX2Max = new NumericUpDown();
            numericUpDownX2Min = new NumericUpDown();
            labelZakresX2 = new Label();
            numericUpDownX1Max = new NumericUpDown();
            numericUpDownX1Min = new NumericUpDown();
            labelZakresX1 = new Label();
            numericUpDownRLok = new NumericUpDown();
            labelRLok = new Label();
            numericUpDownRGlob = new NumericUpDown();
            labelRGlob = new Label();
            numericUpDownRInercji = new NumericUpDown();
            labelRInercji = new Label();
            numericUpDownN = new NumericUpDown();
            labelN = new Label();
            panelOnePlusOne = new Panel();
            numericUpDownZakresDo = new NumericUpDown();
            numericUpDownZakresOd = new NumericUpDown();
            labelZakres = new Label();
            numericUpDownLIteracji = new NumericUpDown();
            labelLIteracji = new Label();
            numericUpDownWspPrzyrostu = new NumericUpDown();
            labelWspPrzyrostu = new Label();
            numericUpDownRozrzut = new NumericUpDown();
            labelRozrzut = new Label();
            comboBoxAlgorithm = new ComboBox();
            labelAlgorithm = new Label();
            panelNavigation = new Panel();
            labelIteration = new Label();
            buttonNext = new Button();
            trackBarIteration = new TrackBar();
            buttonPrevious = new Button();
            dataGridViewData = new DataGridView();
            formsPlot = new ScottPlot.WinForms.FormsPlot();
            panelSettings.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)numericUpDownSeed).BeginInit();
            panelMuPlusLambda.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)numericUpDownMplIteracje).BeginInit();
            ((System.ComponentModel.ISupportInitialize)numericUpDownMutacja).BeginInit();
            ((System.ComponentModel.ISupportInitialize)numericUpDownTurniej).BeginInit();
            ((System.ComponentModel.ISupportInitialize)numericUpDownLambda).BeginInit();
            ((System.ComponentModel.ISupportInitialize)numericUpDownMu).BeginInit();
            panelPso.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)numericUpDownPsoIteracje).BeginInit();
            ((System.ComponentModel.ISupportInitialize)numericUpDownX2Max).BeginInit();
            ((System.ComponentModel.ISupportInitialize)numericUpDownX2Min).BeginInit();
            ((System.ComponentModel.ISupportInitialize)numericUpDownX1Max).BeginInit();
            ((System.ComponentModel.ISupportInitialize)numericUpDownX1Min).BeginInit();
            ((System.ComponentModel.ISupportInitialize)numericUpDownRLok).BeginInit();
            ((System.ComponentModel.ISupportInitialize)numericUpDownRGlob).BeginInit();
            ((System.ComponentModel.ISupportInitialize)numericUpDownRInercji).BeginInit();
            ((System.ComponentModel.ISupportInitialize)numericUpDownN).BeginInit();
            panelOnePlusOne.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)numericUpDownZakresDo).BeginInit();
            ((System.ComponentModel.ISupportInitialize)numericUpDownZakresOd).BeginInit();
            ((System.ComponentModel.ISupportInitialize)numericUpDownLIteracji).BeginInit();
            ((System.ComponentModel.ISupportInitialize)numericUpDownWspPrzyrostu).BeginInit();
            ((System.ComponentModel.ISupportInitialize)numericUpDownRozrzut).BeginInit();
            panelNavigation.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)trackBarIteration).BeginInit();
            ((System.ComponentModel.ISupportInitialize)dataGridViewData).BeginInit();
            SuspendLayout();
            //
            // panelSettings
            //
            panelSettings.Controls.Add(buttonRun);
            panelSettings.Controls.Add(numericUpDownSeed);
            panelSettings.Controls.Add(labelSeed);
            panelSettings.Controls.Add(panelMuPlusLambda);
            panelSettings.Controls.Add(panelPso);
            panelSettings.Controls.Add(panelOnePlusOne);
            panelSettings.Controls.Add(comboBoxAlgorithm);
            panelSettings.Controls.Add(labelAlgorithm);
            panelSettings.Dock = DockStyle.Left;
            panelSettings.Location = new Point(0, 0);
            panelSettings.Name = "panelSettings";
            panelSettings.Size = new Size(220, 760);
            panelSettings.TabIndex = 0;
            //
            // labelAlgorithm
            //
            labelAlgorithm.AutoSize = true;
            labelAlgorithm.Location = new Point(12, 12);
            labelAlgorithm.Name = "labelAlgorithm";
            labelAlgorithm.Size = new Size(57, 15);
            labelAlgorithm.TabIndex = 0;
            labelAlgorithm.Text = "Algorytm";
            //
            // comboBoxAlgorithm
            //
            comboBoxAlgorithm.DropDownStyle = ComboBoxStyle.DropDownList;
            comboBoxAlgorithm.FormattingEnabled = true;
            comboBoxAlgorithm.Items.AddRange(new object[] { "1+1", "PSO", "µ+λ" });
            comboBoxAlgorithm.Location = new Point(12, 32);
            comboBoxAlgorithm.Name = "comboBoxAlgorithm";
            comboBoxAlgorithm.Size = new Size(196, 23);
            comboBoxAlgorithm.TabIndex = 1;
            comboBoxAlgorithm.SelectedIndexChanged += comboBoxAlgorithm_SelectedIndexChanged;
            //
            // panelOnePlusOne
            //
            panelOnePlusOne.Controls.Add(numericUpDownZakresDo);
            panelOnePlusOne.Controls.Add(numericUpDownZakresOd);
            panelOnePlusOne.Controls.Add(labelZakres);
            panelOnePlusOne.Controls.Add(numericUpDownLIteracji);
            panelOnePlusOne.Controls.Add(labelLIteracji);
            panelOnePlusOne.Controls.Add(numericUpDownWspPrzyrostu);
            panelOnePlusOne.Controls.Add(labelWspPrzyrostu);
            panelOnePlusOne.Controls.Add(numericUpDownRozrzut);
            panelOnePlusOne.Controls.Add(labelRozrzut);
            panelOnePlusOne.Location = new Point(0, 70);
            panelOnePlusOne.Name = "panelOnePlusOne";
            panelOnePlusOne.Size = new Size(220, 215);
            panelOnePlusOne.TabIndex = 2;
            //
            // labelRozrzut
            //
            labelRozrzut.AutoSize = true;
            labelRozrzut.Location = new Point(12, 0);
            labelRozrzut.Name = "labelRozrzut";
            labelRozrzut.Size = new Size(122, 15);
            labelRozrzut.TabIndex = 0;
            labelRozrzut.Text = "rozrzut (początkowy)";
            //
            // numericUpDownRozrzut
            //
            numericUpDownRozrzut.DecimalPlaces = 2;
            numericUpDownRozrzut.Increment = new decimal(new int[] { 5, 0, 0, 65536 });
            numericUpDownRozrzut.Location = new Point(12, 20);
            numericUpDownRozrzut.Minimum = new decimal(new int[] { 1, 0, 0, 131072 });
            numericUpDownRozrzut.Name = "numericUpDownRozrzut";
            numericUpDownRozrzut.Size = new Size(196, 23);
            numericUpDownRozrzut.TabIndex = 1;
            numericUpDownRozrzut.Value = new decimal(new int[] { 10, 0, 0, 0 });
            //
            // labelWspPrzyrostu
            //
            labelWspPrzyrostu.AutoSize = true;
            labelWspPrzyrostu.Location = new Point(12, 54);
            labelWspPrzyrostu.Name = "labelWspPrzyrostu";
            labelWspPrzyrostu.Size = new Size(82, 15);
            labelWspPrzyrostu.TabIndex = 2;
            labelWspPrzyrostu.Text = "wsp_przyrostu";
            //
            // numericUpDownWspPrzyrostu
            //
            numericUpDownWspPrzyrostu.DecimalPlaces = 2;
            numericUpDownWspPrzyrostu.Increment = new decimal(new int[] { 5, 0, 0, 131072 });
            numericUpDownWspPrzyrostu.Location = new Point(12, 74);
            numericUpDownWspPrzyrostu.Maximum = new decimal(new int[] { 5, 0, 0, 0 });
            numericUpDownWspPrzyrostu.Minimum = new decimal(new int[] { 1, 0, 0, 0 });
            numericUpDownWspPrzyrostu.Name = "numericUpDownWspPrzyrostu";
            numericUpDownWspPrzyrostu.Size = new Size(196, 23);
            numericUpDownWspPrzyrostu.TabIndex = 3;
            numericUpDownWspPrzyrostu.Value = new decimal(new int[] { 11, 0, 0, 65536 });
            //
            // labelLIteracji
            //
            labelLIteracji.AutoSize = true;
            labelLIteracji.Location = new Point(12, 108);
            labelLIteracji.Name = "labelLIteracji";
            labelLIteracji.Size = new Size(55, 15);
            labelLIteracji.TabIndex = 4;
            labelLIteracji.Text = "l_iteracji";
            //
            // numericUpDownLIteracji
            //
            numericUpDownLIteracji.Location = new Point(12, 128);
            numericUpDownLIteracji.Maximum = new decimal(new int[] { 1000, 0, 0, 0 });
            numericUpDownLIteracji.Minimum = new decimal(new int[] { 1, 0, 0, 0 });
            numericUpDownLIteracji.Name = "numericUpDownLIteracji";
            numericUpDownLIteracji.Size = new Size(196, 23);
            numericUpDownLIteracji.TabIndex = 5;
            numericUpDownLIteracji.Value = new decimal(new int[] { 100, 0, 0, 0 });
            //
            // labelZakres
            //
            labelZakres.AutoSize = true;
            labelZakres.Location = new Point(12, 162);
            labelZakres.Name = "labelZakres";
            labelZakres.Size = new Size(158, 15);
            labelZakres.TabIndex = 6;
            labelZakres.Text = "zakres_zmienności (od / do)";
            //
            // numericUpDownZakresOd
            //
            numericUpDownZakresOd.DecimalPlaces = 1;
            numericUpDownZakresOd.Location = new Point(12, 182);
            numericUpDownZakresOd.Maximum = new decimal(new int[] { 1000, 0, 0, 0 });
            numericUpDownZakresOd.Minimum = new decimal(new int[] { 1000, 0, 0, int.MinValue });
            numericUpDownZakresOd.Name = "numericUpDownZakresOd";
            numericUpDownZakresOd.Size = new Size(94, 23);
            numericUpDownZakresOd.TabIndex = 7;
            //
            // numericUpDownZakresDo
            //
            numericUpDownZakresDo.DecimalPlaces = 1;
            numericUpDownZakresDo.Location = new Point(114, 182);
            numericUpDownZakresDo.Maximum = new decimal(new int[] { 1000, 0, 0, 0 });
            numericUpDownZakresDo.Minimum = new decimal(new int[] { 1000, 0, 0, int.MinValue });
            numericUpDownZakresDo.Name = "numericUpDownZakresDo";
            numericUpDownZakresDo.Size = new Size(94, 23);
            numericUpDownZakresDo.TabIndex = 8;
            numericUpDownZakresDo.Value = new decimal(new int[] { 100, 0, 0, 0 });
            //
            // panelPso
            //
            panelPso.Controls.Add(numericUpDownPsoIteracje);
            panelPso.Controls.Add(labelPsoIteracje);
            panelPso.Controls.Add(numericUpDownX2Max);
            panelPso.Controls.Add(numericUpDownX2Min);
            panelPso.Controls.Add(labelZakresX2);
            panelPso.Controls.Add(numericUpDownX1Max);
            panelPso.Controls.Add(numericUpDownX1Min);
            panelPso.Controls.Add(labelZakresX1);
            panelPso.Controls.Add(numericUpDownRLok);
            panelPso.Controls.Add(labelRLok);
            panelPso.Controls.Add(numericUpDownRGlob);
            panelPso.Controls.Add(labelRGlob);
            panelPso.Controls.Add(numericUpDownRInercji);
            panelPso.Controls.Add(labelRInercji);
            panelPso.Controls.Add(numericUpDownN);
            panelPso.Controls.Add(labelN);
            panelPso.Location = new Point(0, 70);
            panelPso.Name = "panelPso";
            panelPso.Size = new Size(220, 375);
            panelPso.TabIndex = 3;
            //
            // labelN
            //
            labelN.AutoSize = true;
            labelN.Location = new Point(12, 0);
            labelN.Name = "labelN";
            labelN.Size = new Size(122, 15);
            labelN.TabIndex = 0;
            labelN.Text = "N (liczba osobników)";
            //
            // numericUpDownN
            //
            numericUpDownN.Location = new Point(12, 20);
            numericUpDownN.Maximum = new decimal(new int[] { 200, 0, 0, 0 });
            numericUpDownN.Minimum = new decimal(new int[] { 2, 0, 0, 0 });
            numericUpDownN.Name = "numericUpDownN";
            numericUpDownN.Size = new Size(196, 23);
            numericUpDownN.TabIndex = 1;
            numericUpDownN.Value = new decimal(new int[] { 4, 0, 0, 0 });
            //
            // labelRInercji
            //
            labelRInercji.AutoSize = true;
            labelRInercji.Location = new Point(12, 54);
            labelRInercji.Name = "labelRInercji";
            labelRInercji.Size = new Size(52, 15);
            labelRInercji.TabIndex = 2;
            labelRInercji.Text = "r_inercji";
            //
            // numericUpDownRInercji
            //
            numericUpDownRInercji.DecimalPlaces = 2;
            numericUpDownRInercji.Increment = new decimal(new int[] { 5, 0, 0, 131072 });
            numericUpDownRInercji.Location = new Point(12, 74);
            numericUpDownRInercji.Maximum = new decimal(new int[] { 1, 0, 0, 0 });
            numericUpDownRInercji.Name = "numericUpDownRInercji";
            numericUpDownRInercji.Size = new Size(196, 23);
            numericUpDownRInercji.TabIndex = 3;
            numericUpDownRInercji.Value = new decimal(new int[] { 2, 0, 0, 65536 });
            //
            // labelRGlob
            //
            labelRGlob.AutoSize = true;
            labelRGlob.Location = new Point(12, 108);
            labelRGlob.Name = "labelRGlob";
            labelRGlob.Size = new Size(40, 15);
            labelRGlob.TabIndex = 4;
            labelRGlob.Text = "r_glob";
            //
            // numericUpDownRGlob
            //
            numericUpDownRGlob.DecimalPlaces = 2;
            numericUpDownRGlob.Increment = new decimal(new int[] { 5, 0, 0, 131072 });
            numericUpDownRGlob.Location = new Point(12, 128);
            numericUpDownRGlob.Maximum = new decimal(new int[] { 1, 0, 0, 0 });
            numericUpDownRGlob.Name = "numericUpDownRGlob";
            numericUpDownRGlob.Size = new Size(196, 23);
            numericUpDownRGlob.TabIndex = 5;
            numericUpDownRGlob.Value = new decimal(new int[] { 3, 0, 0, 65536 });
            //
            // labelRLok
            //
            labelRLok.AutoSize = true;
            labelRLok.Location = new Point(12, 162);
            labelRLok.Name = "labelRLok";
            labelRLok.Size = new Size(32, 15);
            labelRLok.TabIndex = 6;
            labelRLok.Text = "r_lok";
            //
            // numericUpDownRLok
            //
            numericUpDownRLok.DecimalPlaces = 2;
            numericUpDownRLok.Increment = new decimal(new int[] { 5, 0, 0, 131072 });
            numericUpDownRLok.Location = new Point(12, 182);
            numericUpDownRLok.Maximum = new decimal(new int[] { 1, 0, 0, 0 });
            numericUpDownRLok.Name = "numericUpDownRLok";
            numericUpDownRLok.Size = new Size(196, 23);
            numericUpDownRLok.TabIndex = 7;
            numericUpDownRLok.Value = new decimal(new int[] { 3, 0, 0, 65536 });
            //
            // labelZakresX1
            //
            labelZakresX1.AutoSize = true;
            labelZakresX1.Location = new Point(12, 216);
            labelZakresX1.Name = "labelZakresX1";
            labelZakresX1.Size = new Size(105, 15);
            labelZakresX1.TabIndex = 8;
            labelZakresX1.Text = "x_min,1 / x_max,1";
            //
            // numericUpDownX1Min
            //
            numericUpDownX1Min.DecimalPlaces = 1;
            numericUpDownX1Min.Location = new Point(12, 236);
            numericUpDownX1Min.Maximum = new decimal(new int[] { 1000, 0, 0, 0 });
            numericUpDownX1Min.Minimum = new decimal(new int[] { 1000, 0, 0, int.MinValue });
            numericUpDownX1Min.Name = "numericUpDownX1Min";
            numericUpDownX1Min.Size = new Size(94, 23);
            numericUpDownX1Min.TabIndex = 9;
            //
            // numericUpDownX1Max
            //
            numericUpDownX1Max.DecimalPlaces = 1;
            numericUpDownX1Max.Location = new Point(114, 236);
            numericUpDownX1Max.Maximum = new decimal(new int[] { 1000, 0, 0, 0 });
            numericUpDownX1Max.Minimum = new decimal(new int[] { 1000, 0, 0, int.MinValue });
            numericUpDownX1Max.Name = "numericUpDownX1Max";
            numericUpDownX1Max.Size = new Size(94, 23);
            numericUpDownX1Max.TabIndex = 10;
            numericUpDownX1Max.Value = new decimal(new int[] { 100, 0, 0, 0 });
            //
            // labelZakresX2
            //
            labelZakresX2.AutoSize = true;
            labelZakresX2.Location = new Point(12, 270);
            labelZakresX2.Name = "labelZakresX2";
            labelZakresX2.Size = new Size(105, 15);
            labelZakresX2.TabIndex = 11;
            labelZakresX2.Text = "x_min,2 / x_max,2";
            //
            // numericUpDownX2Min
            //
            numericUpDownX2Min.DecimalPlaces = 1;
            numericUpDownX2Min.Location = new Point(12, 290);
            numericUpDownX2Min.Maximum = new decimal(new int[] { 1000, 0, 0, 0 });
            numericUpDownX2Min.Minimum = new decimal(new int[] { 1000, 0, 0, int.MinValue });
            numericUpDownX2Min.Name = "numericUpDownX2Min";
            numericUpDownX2Min.Size = new Size(94, 23);
            numericUpDownX2Min.TabIndex = 12;
            //
            // numericUpDownX2Max
            //
            numericUpDownX2Max.DecimalPlaces = 1;
            numericUpDownX2Max.Location = new Point(114, 290);
            numericUpDownX2Max.Maximum = new decimal(new int[] { 1000, 0, 0, 0 });
            numericUpDownX2Max.Minimum = new decimal(new int[] { 1000, 0, 0, int.MinValue });
            numericUpDownX2Max.Name = "numericUpDownX2Max";
            numericUpDownX2Max.Size = new Size(94, 23);
            numericUpDownX2Max.TabIndex = 13;
            numericUpDownX2Max.Value = new decimal(new int[] { 100, 0, 0, 0 });
            //
            // labelPsoIteracje
            //
            labelPsoIteracje.AutoSize = true;
            labelPsoIteracje.Location = new Point(12, 324);
            labelPsoIteracje.Name = "labelPsoIteracje";
            labelPsoIteracje.Size = new Size(89, 15);
            labelPsoIteracje.TabIndex = 14;
            labelPsoIteracje.Text = "iteracje_liczba";
            //
            // numericUpDownPsoIteracje
            //
            numericUpDownPsoIteracje.Location = new Point(12, 344);
            numericUpDownPsoIteracje.Maximum = new decimal(new int[] { 1000, 0, 0, 0 });
            numericUpDownPsoIteracje.Minimum = new decimal(new int[] { 1, 0, 0, 0 });
            numericUpDownPsoIteracje.Name = "numericUpDownPsoIteracje";
            numericUpDownPsoIteracje.Size = new Size(196, 23);
            numericUpDownPsoIteracje.TabIndex = 15;
            numericUpDownPsoIteracje.Value = new decimal(new int[] { 30, 0, 0, 0 });
            //
            // panelMuPlusLambda
            //
            panelMuPlusLambda.Controls.Add(numericUpDownMplIteracje);
            panelMuPlusLambda.Controls.Add(labelMplIteracje);
            panelMuPlusLambda.Controls.Add(numericUpDownMutacja);
            panelMuPlusLambda.Controls.Add(labelMutacja);
            panelMuPlusLambda.Controls.Add(numericUpDownTurniej);
            panelMuPlusLambda.Controls.Add(labelTurniej);
            panelMuPlusLambda.Controls.Add(numericUpDownLambda);
            panelMuPlusLambda.Controls.Add(labelLambda);
            panelMuPlusLambda.Controls.Add(numericUpDownMu);
            panelMuPlusLambda.Controls.Add(labelMu);
            panelMuPlusLambda.Location = new Point(0, 70);
            panelMuPlusLambda.Name = "panelMuPlusLambda";
            panelMuPlusLambda.Size = new Size(220, 270);
            panelMuPlusLambda.TabIndex = 4;
            //
            // labelMu
            //
            labelMu.AutoSize = true;
            labelMu.Location = new Point(12, 0);
            labelMu.Name = "labelMu";
            labelMu.Size = new Size(122, 15);
            labelMu.TabIndex = 0;
            labelMu.Text = "µ (pula rodzicielska)";
            //
            // numericUpDownMu
            //
            numericUpDownMu.Location = new Point(12, 20);
            numericUpDownMu.Maximum = new decimal(new int[] { 200, 0, 0, 0 });
            numericUpDownMu.Minimum = new decimal(new int[] { 2, 0, 0, 0 });
            numericUpDownMu.Name = "numericUpDownMu";
            numericUpDownMu.Size = new Size(196, 23);
            numericUpDownMu.TabIndex = 1;
            numericUpDownMu.Value = new decimal(new int[] { 4, 0, 0, 0 });
            numericUpDownMu.ValueChanged += numericUpDownMu_ValueChanged;
            //
            // labelLambda
            //
            labelLambda.AutoSize = true;
            labelLambda.Location = new Point(12, 54);
            labelLambda.Name = "labelLambda";
            labelLambda.Size = new Size(108, 15);
            labelLambda.TabIndex = 2;
            labelLambda.Text = "λ (pula potomna)";
            //
            // numericUpDownLambda
            //
            numericUpDownLambda.Location = new Point(12, 74);
            numericUpDownLambda.Maximum = new decimal(new int[] { 1000, 0, 0, 0 });
            numericUpDownLambda.Minimum = new decimal(new int[] { 1, 0, 0, 0 });
            numericUpDownLambda.Name = "numericUpDownLambda";
            numericUpDownLambda.Size = new Size(196, 23);
            numericUpDownLambda.TabIndex = 3;
            numericUpDownLambda.Value = new decimal(new int[] { 10, 0, 0, 0 });
            //
            // labelTurniej
            //
            labelTurniej.AutoSize = true;
            labelTurniej.Location = new Point(12, 108);
            labelTurniej.Name = "labelTurniej";
            labelTurniej.Size = new Size(139, 15);
            labelTurniej.TabIndex = 4;
            labelTurniej.Text = "turniej_rozmiar (najwyżej µ)";
            //
            // numericUpDownTurniej
            //
            numericUpDownTurniej.Location = new Point(12, 128);
            numericUpDownTurniej.Maximum = new decimal(new int[] { 4, 0, 0, 0 });
            numericUpDownTurniej.Minimum = new decimal(new int[] { 1, 0, 0, 0 });
            numericUpDownTurniej.Name = "numericUpDownTurniej";
            numericUpDownTurniej.Size = new Size(196, 23);
            numericUpDownTurniej.TabIndex = 5;
            numericUpDownTurniej.Value = new decimal(new int[] { 2, 0, 0, 0 });
            //
            // labelMutacja
            //
            labelMutacja.AutoSize = true;
            labelMutacja.Location = new Point(12, 162);
            labelMutacja.Name = "labelMutacja";
            labelMutacja.Size = new Size(92, 15);
            labelMutacja.TabIndex = 6;
            labelMutacja.Text = "mutacja_poziom";
            //
            // numericUpDownMutacja
            //
            numericUpDownMutacja.DecimalPlaces = 2;
            numericUpDownMutacja.Increment = new decimal(new int[] { 5, 0, 0, 65536 });
            numericUpDownMutacja.Location = new Point(12, 182);
            numericUpDownMutacja.Minimum = new decimal(new int[] { 1, 0, 0, 131072 });
            numericUpDownMutacja.Name = "numericUpDownMutacja";
            numericUpDownMutacja.Size = new Size(196, 23);
            numericUpDownMutacja.TabIndex = 7;
            numericUpDownMutacja.Value = new decimal(new int[] { 10, 0, 0, 0 });
            //
            // labelMplIteracje
            //
            labelMplIteracje.AutoSize = true;
            labelMplIteracje.Location = new Point(12, 216);
            labelMplIteracje.Name = "labelMplIteracje";
            labelMplIteracje.Size = new Size(89, 15);
            labelMplIteracje.TabIndex = 8;
            labelMplIteracje.Text = "iteracje_liczba";
            //
            // numericUpDownMplIteracje
            //
            numericUpDownMplIteracje.Location = new Point(12, 236);
            numericUpDownMplIteracje.Maximum = new decimal(new int[] { 1000, 0, 0, 0 });
            numericUpDownMplIteracje.Minimum = new decimal(new int[] { 1, 0, 0, 0 });
            numericUpDownMplIteracje.Name = "numericUpDownMplIteracje";
            numericUpDownMplIteracje.Size = new Size(196, 23);
            numericUpDownMplIteracje.TabIndex = 9;
            numericUpDownMplIteracje.Value = new decimal(new int[] { 20, 0, 0, 0 });
            //
            // labelSeed
            //
            labelSeed.AutoSize = true;
            labelSeed.Location = new Point(12, 456);
            labelSeed.Name = "labelSeed";
            labelSeed.Size = new Size(103, 15);
            labelSeed.TabIndex = 5;
            labelSeed.Text = "Ziarno losowania";
            //
            // numericUpDownSeed
            //
            numericUpDownSeed.Location = new Point(12, 476);
            numericUpDownSeed.Maximum = new decimal(new int[] { 1000000, 0, 0, 0 });
            numericUpDownSeed.Name = "numericUpDownSeed";
            numericUpDownSeed.Size = new Size(196, 23);
            numericUpDownSeed.TabIndex = 6;
            numericUpDownSeed.Value = new decimal(new int[] { 123, 0, 0, 0 });
            //
            // buttonRun
            //
            buttonRun.BackColor = Color.FromArgb(0, 120, 215);
            buttonRun.Cursor = Cursors.Hand;
            buttonRun.FlatAppearance.BorderSize = 0;
            buttonRun.FlatStyle = FlatStyle.Flat;
            buttonRun.Font = new Font("Segoe UI", 9F, FontStyle.Bold);
            buttonRun.ForeColor = Color.White;
            buttonRun.Location = new Point(12, 516);
            buttonRun.Name = "buttonRun";
            buttonRun.Size = new Size(196, 36);
            buttonRun.TabIndex = 7;
            buttonRun.Text = "Uruchom";
            buttonRun.UseVisualStyleBackColor = false;
            buttonRun.Click += buttonRun_Click;
            //
            // panelNavigation
            //
            panelNavigation.Controls.Add(labelIteration);
            panelNavigation.Controls.Add(buttonNext);
            panelNavigation.Controls.Add(trackBarIteration);
            panelNavigation.Controls.Add(buttonPrevious);
            panelNavigation.Dock = DockStyle.Bottom;
            panelNavigation.Location = new Point(220, 710);
            panelNavigation.Name = "panelNavigation";
            panelNavigation.Size = new Size(1060, 50);
            panelNavigation.TabIndex = 1;
            //
            // buttonPrevious
            //
            buttonPrevious.Location = new Point(8, 10);
            buttonPrevious.Name = "buttonPrevious";
            buttonPrevious.Size = new Size(40, 30);
            buttonPrevious.TabIndex = 0;
            buttonPrevious.Text = "◀";
            buttonPrevious.UseVisualStyleBackColor = true;
            buttonPrevious.Click += buttonPrevious_Click;
            //
            // trackBarIteration
            //
            trackBarIteration.Anchor = AnchorStyles.Top | AnchorStyles.Left | AnchorStyles.Right;
            trackBarIteration.LargeChange = 1;
            trackBarIteration.Location = new Point(56, 4);
            trackBarIteration.Maximum = 0;
            trackBarIteration.Name = "trackBarIteration";
            trackBarIteration.Size = new Size(800, 45);
            trackBarIteration.TabIndex = 1;
            trackBarIteration.ValueChanged += trackBarIteration_ValueChanged;
            //
            // buttonNext
            //
            buttonNext.Anchor = AnchorStyles.Top | AnchorStyles.Right;
            buttonNext.Location = new Point(864, 10);
            buttonNext.Name = "buttonNext";
            buttonNext.Size = new Size(40, 30);
            buttonNext.TabIndex = 2;
            buttonNext.Text = "▶";
            buttonNext.UseVisualStyleBackColor = true;
            buttonNext.Click += buttonNext_Click;
            //
            // labelIteration
            //
            labelIteration.Anchor = AnchorStyles.Top | AnchorStyles.Right;
            labelIteration.Location = new Point(912, 15);
            labelIteration.Name = "labelIteration";
            labelIteration.Size = new Size(140, 20);
            labelIteration.TabIndex = 3;
            labelIteration.Text = "Iteracja - / -";
            //
            // dataGridViewData
            //
            dataGridViewData.AllowUserToAddRows = false;
            dataGridViewData.AllowUserToDeleteRows = false;
            dataGridViewData.AllowUserToResizeRows = false;
            dataGridViewData.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill;
            dataGridViewData.BackgroundColor = SystemColors.Window;
            dataGridViewDataCellStyle.Alignment = DataGridViewContentAlignment.MiddleLeft;
            dataGridViewDataCellStyle.BackColor = SystemColors.Window;
            dataGridViewDataCellStyle.Font = new Font("Segoe UI", 9F);
            dataGridViewDataCellStyle.ForeColor = SystemColors.ControlText;
            dataGridViewDataCellStyle.WrapMode = DataGridViewTriState.False;
            dataGridViewDataCellStyle.SelectionBackColor = SystemColors.Window;
            dataGridViewDataCellStyle.SelectionForeColor = SystemColors.ControlText;
            dataGridViewData.DefaultCellStyle = dataGridViewDataCellStyle;
            dataGridViewData.ColumnHeadersHeightSizeMode = DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            dataGridViewData.Dock = DockStyle.Right;
            dataGridViewData.Location = new Point(940, 0);
            dataGridViewData.Name = "dataGridViewData";
            dataGridViewData.ReadOnly = true;
            dataGridViewData.RowHeadersVisible = false;
            dataGridViewData.SelectionMode = DataGridViewSelectionMode.FullRowSelect;
            dataGridViewData.Size = new Size(340, 710);
            dataGridViewData.TabIndex = 2;
            //
            // formsPlot
            //
            formsPlot.DisplayScale = 1F;
            formsPlot.Dock = DockStyle.Fill;
            formsPlot.Location = new Point(220, 0);
            formsPlot.Name = "formsPlot";
            formsPlot.Size = new Size(720, 710);
            formsPlot.TabIndex = 3;
            //
            // Form1
            //
            AutoScaleDimensions = new SizeF(7F, 15F);
            AutoScaleMode = AutoScaleMode.Font;
            ClientSize = new Size(1280, 760);
            Controls.Add(formsPlot);
            Controls.Add(dataGridViewData);
            Controls.Add(panelNavigation);
            Controls.Add(panelSettings);
            MinimumSize = new Size(1000, 640);
            Name = "Form1";
            StartPosition = FormStartPosition.CenterScreen;
            Text = "Algorytmy ewolucyjne";
            Shown += Form1_Shown;
            panelSettings.ResumeLayout(false);
            panelSettings.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)numericUpDownSeed).EndInit();
            panelMuPlusLambda.ResumeLayout(false);
            panelMuPlusLambda.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)numericUpDownMplIteracje).EndInit();
            ((System.ComponentModel.ISupportInitialize)numericUpDownMutacja).EndInit();
            ((System.ComponentModel.ISupportInitialize)numericUpDownTurniej).EndInit();
            ((System.ComponentModel.ISupportInitialize)numericUpDownLambda).EndInit();
            ((System.ComponentModel.ISupportInitialize)numericUpDownMu).EndInit();
            panelPso.ResumeLayout(false);
            panelPso.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)numericUpDownPsoIteracje).EndInit();
            ((System.ComponentModel.ISupportInitialize)numericUpDownX2Max).EndInit();
            ((System.ComponentModel.ISupportInitialize)numericUpDownX2Min).EndInit();
            ((System.ComponentModel.ISupportInitialize)numericUpDownX1Max).EndInit();
            ((System.ComponentModel.ISupportInitialize)numericUpDownX1Min).EndInit();
            ((System.ComponentModel.ISupportInitialize)numericUpDownRLok).EndInit();
            ((System.ComponentModel.ISupportInitialize)numericUpDownRGlob).EndInit();
            ((System.ComponentModel.ISupportInitialize)numericUpDownRInercji).EndInit();
            ((System.ComponentModel.ISupportInitialize)numericUpDownN).EndInit();
            panelOnePlusOne.ResumeLayout(false);
            panelOnePlusOne.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)numericUpDownZakresDo).EndInit();
            ((System.ComponentModel.ISupportInitialize)numericUpDownZakresOd).EndInit();
            ((System.ComponentModel.ISupportInitialize)numericUpDownLIteracji).EndInit();
            ((System.ComponentModel.ISupportInitialize)numericUpDownWspPrzyrostu).EndInit();
            ((System.ComponentModel.ISupportInitialize)numericUpDownRozrzut).EndInit();
            panelNavigation.ResumeLayout(false);
            panelNavigation.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)trackBarIteration).EndInit();
            ((System.ComponentModel.ISupportInitialize)dataGridViewData).EndInit();
            ResumeLayout(false);
        }

        #endregion

        private Panel panelSettings;
        private Label labelAlgorithm;
        private ComboBox comboBoxAlgorithm;
        private Panel panelOnePlusOne;
        private Label labelRozrzut;
        private NumericUpDown numericUpDownRozrzut;
        private Label labelWspPrzyrostu;
        private NumericUpDown numericUpDownWspPrzyrostu;
        private Label labelLIteracji;
        private NumericUpDown numericUpDownLIteracji;
        private Label labelZakres;
        private NumericUpDown numericUpDownZakresOd;
        private NumericUpDown numericUpDownZakresDo;
        private Panel panelPso;
        private Label labelN;
        private NumericUpDown numericUpDownN;
        private Label labelRInercji;
        private NumericUpDown numericUpDownRInercji;
        private Label labelRGlob;
        private NumericUpDown numericUpDownRGlob;
        private Label labelRLok;
        private NumericUpDown numericUpDownRLok;
        private Label labelZakresX1;
        private NumericUpDown numericUpDownX1Min;
        private NumericUpDown numericUpDownX1Max;
        private Label labelZakresX2;
        private NumericUpDown numericUpDownX2Min;
        private NumericUpDown numericUpDownX2Max;
        private Label labelPsoIteracje;
        private NumericUpDown numericUpDownPsoIteracje;
        private Panel panelMuPlusLambda;
        private Label labelMu;
        private NumericUpDown numericUpDownMu;
        private Label labelLambda;
        private NumericUpDown numericUpDownLambda;
        private Label labelTurniej;
        private NumericUpDown numericUpDownTurniej;
        private Label labelMutacja;
        private NumericUpDown numericUpDownMutacja;
        private Label labelMplIteracje;
        private NumericUpDown numericUpDownMplIteracje;
        private Label labelSeed;
        private NumericUpDown numericUpDownSeed;
        private Button buttonRun;
        private Panel panelNavigation;
        private Button buttonPrevious;
        private TrackBar trackBarIteration;
        private Button buttonNext;
        private Label labelIteration;
        private DataGridView dataGridViewData;
        private ScottPlot.WinForms.FormsPlot formsPlot;
    }
}
