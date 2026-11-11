namespace Grouping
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
            DataGridViewCellStyle dataGridViewStatsCellStyle = new DataGridViewCellStyle();
            panelSettings = new Panel();
            buttonRun = new Button();
            numericUpDownThreshold = new NumericUpDown();
            labelThreshold = new Label();
            numericUpDownFcmM = new NumericUpDown();
            labelFcmM = new Label();
            comboBoxAlgorithm = new ComboBox();
            labelAlgorithm = new Label();
            numericUpDownSeed = new NumericUpDown();
            labelSeed = new Label();
            numericUpDownIterations = new NumericUpDown();
            labelIterations = new Label();
            numericUpDownGroups = new NumericUpDown();
            labelGroups = new Label();
            numericUpDownMinkowski = new NumericUpDown();
            labelMinkowski = new Label();
            comboBoxDistance = new ComboBox();
            labelDistance = new Label();
            panelNavigation = new Panel();
            labelIteration = new Label();
            buttonNext = new Button();
            trackBarIteration = new TrackBar();
            buttonPrevious = new Button();
            dataGridViewStats = new DataGridView();
            columnGroup = new DataGridViewTextBoxColumn();
            columnCenterX1 = new DataGridViewTextBoxColumn();
            columnCenterX2 = new DataGridViewTextBoxColumn();
            columnCount = new DataGridViewTextBoxColumn();
            columnMinX1 = new DataGridViewTextBoxColumn();
            columnMaxX1 = new DataGridViewTextBoxColumn();
            columnMinX2 = new DataGridViewTextBoxColumn();
            columnMaxX2 = new DataGridViewTextBoxColumn();
            formsPlot = new ScottPlot.WinForms.FormsPlot();
            panelSettings.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)numericUpDownThreshold).BeginInit();
            ((System.ComponentModel.ISupportInitialize)numericUpDownFcmM).BeginInit();
            ((System.ComponentModel.ISupportInitialize)numericUpDownSeed).BeginInit();
            ((System.ComponentModel.ISupportInitialize)numericUpDownIterations).BeginInit();
            ((System.ComponentModel.ISupportInitialize)numericUpDownGroups).BeginInit();
            ((System.ComponentModel.ISupportInitialize)numericUpDownMinkowski).BeginInit();
            panelNavigation.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)trackBarIteration).BeginInit();
            ((System.ComponentModel.ISupportInitialize)dataGridViewStats).BeginInit();
            SuspendLayout();
            //
            // panelSettings
            //
            panelSettings.Controls.Add(buttonRun);
            panelSettings.Controls.Add(numericUpDownThreshold);
            panelSettings.Controls.Add(labelThreshold);
            panelSettings.Controls.Add(numericUpDownFcmM);
            panelSettings.Controls.Add(labelFcmM);
            panelSettings.Controls.Add(numericUpDownSeed);
            panelSettings.Controls.Add(labelSeed);
            panelSettings.Controls.Add(numericUpDownIterations);
            panelSettings.Controls.Add(labelIterations);
            panelSettings.Controls.Add(numericUpDownGroups);
            panelSettings.Controls.Add(labelGroups);
            panelSettings.Controls.Add(numericUpDownMinkowski);
            panelSettings.Controls.Add(labelMinkowski);
            panelSettings.Controls.Add(comboBoxDistance);
            panelSettings.Controls.Add(labelDistance);
            panelSettings.Controls.Add(comboBoxAlgorithm);
            panelSettings.Controls.Add(labelAlgorithm);
            panelSettings.Dock = DockStyle.Left;
            panelSettings.Location = new Point(0, 0);
            panelSettings.Name = "panelSettings";
            panelSettings.Size = new Size(220, 761);
            panelSettings.TabIndex = 0;
            //
            // labelAlgorithm
            //
            labelAlgorithm.AutoSize = true;
            labelAlgorithm.Location = new Point(12, 12);
            labelAlgorithm.Name = "labelAlgorithm";
            labelAlgorithm.Size = new Size(61, 15);
            labelAlgorithm.TabIndex = 0;
            labelAlgorithm.Text = "Algorytm";
            //
            // comboBoxAlgorithm
            //
            comboBoxAlgorithm.DropDownStyle = ComboBoxStyle.DropDownList;
            comboBoxAlgorithm.FormattingEnabled = true;
            comboBoxAlgorithm.Items.AddRange(new object[] { "k-średnie", "Fuzzy c-means" });
            comboBoxAlgorithm.Location = new Point(12, 32);
            comboBoxAlgorithm.Name = "comboBoxAlgorithm";
            comboBoxAlgorithm.Size = new Size(196, 23);
            comboBoxAlgorithm.TabIndex = 1;
            comboBoxAlgorithm.SelectedIndexChanged += comboBoxAlgorithm_SelectedIndexChanged;
            //
            // labelDistance
            //
            labelDistance.AutoSize = true;
            labelDistance.Location = new Point(12, 66);
            labelDistance.Name = "labelDistance";
            labelDistance.Size = new Size(110, 15);
            labelDistance.TabIndex = 2;
            labelDistance.Text = "Miara odległości";
            //
            // comboBoxDistance
            //
            comboBoxDistance.DropDownStyle = ComboBoxStyle.DropDownList;
            comboBoxDistance.FormattingEnabled = true;
            comboBoxDistance.Items.AddRange(new object[] { "Euklidesowa", "Manhattan", "Czebyszewa", "Minkowskiego", "Tylko x1" });
            comboBoxDistance.Location = new Point(12, 86);
            comboBoxDistance.Name = "comboBoxDistance";
            comboBoxDistance.Size = new Size(196, 23);
            comboBoxDistance.TabIndex = 3;
            comboBoxDistance.SelectedIndexChanged += comboBoxDistance_SelectedIndexChanged;
            //
            // labelMinkowski
            //
            labelMinkowski.AutoSize = true;
            labelMinkowski.Location = new Point(12, 120);
            labelMinkowski.Name = "labelMinkowski";
            labelMinkowski.Size = new Size(160, 15);
            labelMinkowski.TabIndex = 4;
            labelMinkowski.Text = "Parametr Minkowskiego (p)";
            //
            // numericUpDownMinkowski
            //
            numericUpDownMinkowski.DecimalPlaces = 1;
            numericUpDownMinkowski.Increment = new decimal(new int[] { 5, 0, 0, 65536 });
            numericUpDownMinkowski.Location = new Point(12, 140);
            numericUpDownMinkowski.Maximum = new decimal(new int[] { 10, 0, 0, 0 });
            numericUpDownMinkowski.Minimum = new decimal(new int[] { 1, 0, 0, 65536 });
            numericUpDownMinkowski.Name = "numericUpDownMinkowski";
            numericUpDownMinkowski.Size = new Size(196, 23);
            numericUpDownMinkowski.TabIndex = 5;
            numericUpDownMinkowski.Value = new decimal(new int[] { 3, 0, 0, 0 });
            //
            // labelGroups
            //
            labelGroups.AutoSize = true;
            labelGroups.Location = new Point(12, 174);
            labelGroups.Name = "labelGroups";
            labelGroups.Size = new Size(96, 15);
            labelGroups.TabIndex = 6;
            labelGroups.Text = "Liczba grup (m)";
            //
            // numericUpDownGroups
            //
            numericUpDownGroups.Location = new Point(12, 194);
            numericUpDownGroups.Maximum = new decimal(new int[] { 101, 0, 0, 0 });
            numericUpDownGroups.Minimum = new decimal(new int[] { 1, 0, 0, 0 });
            numericUpDownGroups.Name = "numericUpDownGroups";
            numericUpDownGroups.Size = new Size(196, 23);
            numericUpDownGroups.TabIndex = 7;
            numericUpDownGroups.Value = new decimal(new int[] { 3, 0, 0, 0 });
            //
            // labelIterations
            //
            labelIterations.AutoSize = true;
            labelIterations.Location = new Point(12, 228);
            labelIterations.Name = "labelIterations";
            labelIterations.Size = new Size(88, 15);
            labelIterations.TabIndex = 8;
            labelIterations.Text = "Liczba iteracji";
            //
            // numericUpDownIterations
            //
            numericUpDownIterations.Location = new Point(12, 248);
            numericUpDownIterations.Maximum = new decimal(new int[] { 1000, 0, 0, 0 });
            numericUpDownIterations.Name = "numericUpDownIterations";
            numericUpDownIterations.Size = new Size(196, 23);
            numericUpDownIterations.TabIndex = 9;
            numericUpDownIterations.Value = new decimal(new int[] { 10, 0, 0, 0 });
            //
            // labelSeed
            //
            labelSeed.AutoSize = true;
            labelSeed.Location = new Point(12, 282);
            labelSeed.Name = "labelSeed";
            labelSeed.Size = new Size(103, 15);
            labelSeed.TabIndex = 10;
            labelSeed.Text = "Ziarno losowania";
            //
            // numericUpDownSeed
            //
            numericUpDownSeed.Location = new Point(12, 302);
            numericUpDownSeed.Maximum = new decimal(new int[] { 1000000, 0, 0, 0 });
            numericUpDownSeed.Name = "numericUpDownSeed";
            numericUpDownSeed.Size = new Size(196, 23);
            numericUpDownSeed.TabIndex = 11;
            numericUpDownSeed.Value = new decimal(new int[] { 123, 0, 0, 0 });
            //
            // labelFcmM
            //
            labelFcmM.AutoSize = true;
            labelFcmM.Location = new Point(12, 336);
            labelFcmM.Name = "labelFcmM";
            labelFcmM.Size = new Size(180, 15);
            labelFcmM.TabIndex = 12;
            labelFcmM.Text = "Współczynnik rozmycia (fcm_m)";
            //
            // numericUpDownFcmM
            //
            numericUpDownFcmM.DecimalPlaces = 1;
            numericUpDownFcmM.Increment = new decimal(new int[] { 1, 0, 0, 65536 });
            numericUpDownFcmM.Location = new Point(12, 356);
            numericUpDownFcmM.Maximum = new decimal(new int[] { 10, 0, 0, 0 });
            numericUpDownFcmM.Minimum = new decimal(new int[] { 11, 0, 0, 65536 });
            numericUpDownFcmM.Name = "numericUpDownFcmM";
            numericUpDownFcmM.Size = new Size(196, 23);
            numericUpDownFcmM.TabIndex = 13;
            numericUpDownFcmM.Value = new decimal(new int[] { 2, 0, 0, 0 });
            //
            // labelThreshold
            //
            labelThreshold.AutoSize = true;
            labelThreshold.Location = new Point(12, 390);
            labelThreshold.Name = "labelThreshold";
            labelThreshold.Size = new Size(170, 15);
            labelThreshold.TabIndex = 14;
            labelThreshold.Text = "Próg przynależności do grupy";
            //
            // numericUpDownThreshold
            //
            numericUpDownThreshold.DecimalPlaces = 2;
            numericUpDownThreshold.Increment = new decimal(new int[] { 5, 0, 0, 131072 });
            numericUpDownThreshold.Location = new Point(12, 410);
            numericUpDownThreshold.Maximum = new decimal(new int[] { 95, 0, 0, 131072 });
            numericUpDownThreshold.Minimum = new decimal(new int[] { 5, 0, 0, 65536 });
            numericUpDownThreshold.Name = "numericUpDownThreshold";
            numericUpDownThreshold.Size = new Size(196, 23);
            numericUpDownThreshold.TabIndex = 15;
            numericUpDownThreshold.Value = new decimal(new int[] { 6, 0, 0, 65536 });
            //
            // buttonRun
            //
            buttonRun.BackColor = Color.FromArgb(0, 120, 215);
            buttonRun.Cursor = Cursors.Hand;
            buttonRun.FlatAppearance.BorderSize = 0;
            buttonRun.FlatStyle = FlatStyle.Flat;
            buttonRun.Font = new Font("Segoe UI", 9F, FontStyle.Bold);
            buttonRun.ForeColor = Color.White;
            buttonRun.Location = new Point(12, 454);
            buttonRun.Name = "buttonRun";
            buttonRun.Size = new Size(196, 36);
            buttonRun.TabIndex = 16;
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
            panelNavigation.Location = new Point(220, 541);
            panelNavigation.Name = "panelNavigation";
            panelNavigation.Size = new Size(964, 50);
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
            trackBarIteration.Size = new Size(704, 45);
            trackBarIteration.TabIndex = 1;
            trackBarIteration.ValueChanged += trackBarIteration_ValueChanged;
            //
            // buttonNext
            //
            buttonNext.Anchor = AnchorStyles.Top | AnchorStyles.Right;
            buttonNext.Location = new Point(768, 10);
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
            labelIteration.Location = new Point(816, 15);
            labelIteration.Name = "labelIteration";
            labelIteration.Size = new Size(140, 20);
            labelIteration.TabIndex = 3;
            labelIteration.Text = "Iteracja - / -";
            //
            // dataGridViewStats
            //
            dataGridViewStats.AllowUserToAddRows = false;
            dataGridViewStats.AllowUserToDeleteRows = false;
            dataGridViewStats.AllowUserToResizeRows = false;
            dataGridViewStats.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill;
            dataGridViewStats.BackgroundColor = SystemColors.Window;
            dataGridViewStatsCellStyle.Alignment = DataGridViewContentAlignment.MiddleLeft;
            dataGridViewStatsCellStyle.BackColor = SystemColors.Window;
            dataGridViewStatsCellStyle.Font = new Font("Segoe UI", 9F);
            dataGridViewStatsCellStyle.ForeColor = SystemColors.ControlText;
            dataGridViewStatsCellStyle.WrapMode = DataGridViewTriState.False;
            dataGridViewStatsCellStyle.SelectionBackColor = SystemColors.Window;
            dataGridViewStatsCellStyle.SelectionForeColor = SystemColors.ControlText;
            dataGridViewStats.DefaultCellStyle = dataGridViewStatsCellStyle;
            dataGridViewStats.ColumnHeadersHeightSizeMode = DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            dataGridViewStats.Columns.AddRange(new DataGridViewColumn[] { columnGroup, columnCenterX1, columnCenterX2, columnCount, columnMinX1, columnMaxX1, columnMinX2, columnMaxX2 });
            dataGridViewStats.Dock = DockStyle.Bottom;
            dataGridViewStats.Location = new Point(220, 591);
            dataGridViewStats.Name = "dataGridViewStats";
            dataGridViewStats.ReadOnly = true;
            dataGridViewStats.RowHeadersVisible = false;
            dataGridViewStats.SelectionMode = DataGridViewSelectionMode.FullRowSelect;
            dataGridViewStats.Size = new Size(964, 170);
            dataGridViewStats.TabIndex = 2;
            //
            // columnGroup
            //
            columnGroup.HeaderText = "Grupa";
            columnGroup.Name = "columnGroup";
            columnGroup.ReadOnly = true;
            //
            // columnCenterX1
            //
            columnCenterX1.HeaderText = "Środek x1";
            columnCenterX1.Name = "columnCenterX1";
            columnCenterX1.ReadOnly = true;
            //
            // columnCenterX2
            //
            columnCenterX2.HeaderText = "Środek x2";
            columnCenterX2.Name = "columnCenterX2";
            columnCenterX2.ReadOnly = true;
            //
            // columnCount
            //
            columnCount.HeaderText = "Liczba próbek";
            columnCount.Name = "columnCount";
            columnCount.ReadOnly = true;
            //
            // columnMinX1
            //
            columnMinX1.HeaderText = "min x1";
            columnMinX1.Name = "columnMinX1";
            columnMinX1.ReadOnly = true;
            //
            // columnMaxX1
            //
            columnMaxX1.HeaderText = "max x1";
            columnMaxX1.Name = "columnMaxX1";
            columnMaxX1.ReadOnly = true;
            //
            // columnMinX2
            //
            columnMinX2.HeaderText = "min x2";
            columnMinX2.Name = "columnMinX2";
            columnMinX2.ReadOnly = true;
            //
            // columnMaxX2
            //
            columnMaxX2.HeaderText = "max x2";
            columnMaxX2.Name = "columnMaxX2";
            columnMaxX2.ReadOnly = true;
            //
            // formsPlot
            //
            formsPlot.DisplayScale = 1F;
            formsPlot.Dock = DockStyle.Fill;
            formsPlot.Location = new Point(220, 0);
            formsPlot.Name = "formsPlot";
            formsPlot.Size = new Size(964, 541);
            formsPlot.TabIndex = 3;
            //
            // Form1
            //
            AutoScaleDimensions = new SizeF(7F, 15F);
            AutoScaleMode = AutoScaleMode.Font;
            ClientSize = new Size(1184, 761);
            Controls.Add(formsPlot);
            Controls.Add(panelNavigation);
            Controls.Add(dataGridViewStats);
            Controls.Add(panelSettings);
            MinimumSize = new Size(900, 600);
            Name = "Form1";
            StartPosition = FormStartPosition.CenterScreen;
            Text = "Grupowanie";
            Shown += Form1_Shown;
            panelSettings.ResumeLayout(false);
            panelSettings.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)numericUpDownThreshold).EndInit();
            ((System.ComponentModel.ISupportInitialize)numericUpDownFcmM).EndInit();
            ((System.ComponentModel.ISupportInitialize)numericUpDownSeed).EndInit();
            ((System.ComponentModel.ISupportInitialize)numericUpDownIterations).EndInit();
            ((System.ComponentModel.ISupportInitialize)numericUpDownGroups).EndInit();
            ((System.ComponentModel.ISupportInitialize)numericUpDownMinkowski).EndInit();
            panelNavigation.ResumeLayout(false);
            panelNavigation.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)trackBarIteration).EndInit();
            ((System.ComponentModel.ISupportInitialize)dataGridViewStats).EndInit();
            ResumeLayout(false);
        }

        #endregion

        private Panel panelSettings;
        private Label labelAlgorithm;
        private ComboBox comboBoxAlgorithm;
        private Label labelFcmM;
        private NumericUpDown numericUpDownFcmM;
        private Label labelThreshold;
        private NumericUpDown numericUpDownThreshold;
        private Label labelDistance;
        private ComboBox comboBoxDistance;
        private Label labelMinkowski;
        private NumericUpDown numericUpDownMinkowski;
        private Label labelGroups;
        private NumericUpDown numericUpDownGroups;
        private Label labelIterations;
        private NumericUpDown numericUpDownIterations;
        private Label labelSeed;
        private NumericUpDown numericUpDownSeed;
        private Button buttonRun;
        private Panel panelNavigation;
        private Button buttonPrevious;
        private TrackBar trackBarIteration;
        private Button buttonNext;
        private Label labelIteration;
        private DataGridView dataGridViewStats;
        private DataGridViewTextBoxColumn columnGroup;
        private DataGridViewTextBoxColumn columnCenterX1;
        private DataGridViewTextBoxColumn columnCenterX2;
        private DataGridViewTextBoxColumn columnCount;
        private DataGridViewTextBoxColumn columnMinX1;
        private DataGridViewTextBoxColumn columnMaxX1;
        private DataGridViewTextBoxColumn columnMinX2;
        private DataGridViewTextBoxColumn columnMaxX2;
        private ScottPlot.WinForms.FormsPlot formsPlot;
    }
}
