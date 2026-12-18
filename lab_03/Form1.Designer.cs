namespace lab_03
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
            DataGridViewCellStyle dataGridViewResultsCellStyle = new DataGridViewCellStyle();
            DataGridViewCellStyle dataGridViewStepsCellStyle = new DataGridViewCellStyle();
            panelSettings = new Panel();
            labelTest = new Label();
            comboBoxTest = new ComboBox();
            labelMetric = new Label();
            comboBoxMetric = new ComboBox();
            labelVisualization = new Label();
            labelPattern = new Label();
            comboBoxPattern = new ComboBox();
            labelDirection = new Label();
            comboBoxDirection = new ComboBox();
            panelNavigation = new Panel();
            buttonPrevious = new Button();
            trackBarStep = new TrackBar();
            buttonNext = new Button();
            labelStep = new Label();
            panelRight = new Panel();
            dataGridViewSteps = new DataGridView();
            labelSteps = new Label();
            dataGridViewResults = new DataGridView();
            labelResults = new Label();
            formsPlot = new ScottPlot.WinForms.FormsPlot();
            panelSettings.SuspendLayout();
            panelNavigation.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)trackBarStep).BeginInit();
            panelRight.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)dataGridViewSteps).BeginInit();
            ((System.ComponentModel.ISupportInitialize)dataGridViewResults).BeginInit();
            SuspendLayout();
            //
            // panelSettings
            //
            panelSettings.Controls.Add(labelTest);
            panelSettings.Controls.Add(comboBoxTest);
            panelSettings.Controls.Add(labelMetric);
            panelSettings.Controls.Add(comboBoxMetric);
            panelSettings.Controls.Add(labelVisualization);
            panelSettings.Controls.Add(labelPattern);
            panelSettings.Controls.Add(comboBoxPattern);
            panelSettings.Controls.Add(labelDirection);
            panelSettings.Controls.Add(comboBoxDirection);
            panelSettings.Dock = DockStyle.Left;
            panelSettings.Location = new Point(0, 0);
            panelSettings.Name = "panelSettings";
            panelSettings.Size = new Size(230, 710);
            panelSettings.TabIndex = 0;
            //
            // labelTest
            //
            labelTest.AutoSize = true;
            labelTest.Font = new Font("Segoe UI", 9F, FontStyle.Bold);
            labelTest.Location = new Point(12, 12);
            labelTest.Name = "labelTest";
            labelTest.Size = new Size(98, 15);
            labelTest.TabIndex = 0;
            labelTest.Text = "Bitmapa testowa";
            //
            // comboBoxTest
            //
            comboBoxTest.DropDownStyle = ComboBoxStyle.DropDownList;
            comboBoxTest.Items.AddRange(new object[] { "znaki_tst{1}", "znaki_tst{2}", "znaki_tst{3}", "znaki_tst{1} przesunięta w lewo o 1" });
            comboBoxTest.Location = new Point(12, 32);
            comboBoxTest.Name = "comboBoxTest";
            comboBoxTest.Size = new Size(206, 23);
            comboBoxTest.TabIndex = 1;
            comboBoxTest.SelectedIndexChanged += comboBoxTest_SelectedIndexChanged;
            //
            // labelMetric
            //
            labelMetric.AutoSize = true;
            labelMetric.Font = new Font("Segoe UI", 9F, FontStyle.Bold);
            labelMetric.Location = new Point(12, 70);
            labelMetric.Name = "labelMetric";
            labelMetric.Size = new Size(112, 15);
            labelMetric.TabIndex = 2;
            labelMetric.Text = "Metryka odległości";
            //
            // comboBoxMetric
            //
            comboBoxMetric.DropDownStyle = ComboBoxStyle.DropDownList;
            comboBoxMetric.Items.AddRange(new object[] { "Euklidesowa", "Manhattan", "Czebyszewa" });
            comboBoxMetric.Location = new Point(12, 90);
            comboBoxMetric.Name = "comboBoxMetric";
            comboBoxMetric.Size = new Size(206, 23);
            comboBoxMetric.TabIndex = 3;
            comboBoxMetric.SelectedIndexChanged += comboBoxMetric_SelectedIndexChanged;
            //
            // labelVisualization
            //
            labelVisualization.AutoSize = true;
            labelVisualization.Font = new Font("Segoe UI", 10F, FontStyle.Bold);
            labelVisualization.Location = new Point(12, 140);
            labelVisualization.Name = "labelVisualization";
            labelVisualization.Size = new Size(138, 19);
            labelVisualization.TabIndex = 4;
            labelVisualization.Text = "Wizualizacja kroków";
            //
            // labelPattern
            //
            labelPattern.AutoSize = true;
            labelPattern.Font = new Font("Segoe UI", 9F, FontStyle.Bold);
            labelPattern.Location = new Point(12, 170);
            labelPattern.Name = "labelPattern";
            labelPattern.Size = new Size(110, 15);
            labelPattern.TabIndex = 5;
            labelPattern.Text = "Bitmapa wzorcowa";
            //
            // comboBoxPattern
            //
            comboBoxPattern.DropDownStyle = ComboBoxStyle.DropDownList;
            comboBoxPattern.Items.AddRange(new object[] { "znaki_wz{1}", "znaki_wz{2}", "znaki_wz{3}" });
            comboBoxPattern.Location = new Point(12, 190);
            comboBoxPattern.Name = "comboBoxPattern";
            comboBoxPattern.Size = new Size(206, 23);
            comboBoxPattern.TabIndex = 6;
            comboBoxPattern.SelectedIndexChanged += comboBoxPattern_SelectedIndexChanged;
            //
            // labelDirection
            //
            labelDirection.AutoSize = true;
            labelDirection.Font = new Font("Segoe UI", 9F, FontStyle.Bold);
            labelDirection.Location = new Point(12, 228);
            labelDirection.Name = "labelDirection";
            labelDirection.Size = new Size(53, 15);
            labelDirection.TabIndex = 7;
            labelDirection.Text = "Kierunek";
            //
            // comboBoxDirection
            //
            comboBoxDirection.DropDownStyle = ComboBoxStyle.DropDownList;
            comboBoxDirection.Items.AddRange(new object[] { "BA = testowa, BB = wzorcowa", "BA = wzorcowa, BB = testowa" });
            comboBoxDirection.Location = new Point(12, 248);
            comboBoxDirection.Name = "comboBoxDirection";
            comboBoxDirection.Size = new Size(206, 23);
            comboBoxDirection.TabIndex = 8;
            comboBoxDirection.SelectedIndexChanged += comboBoxDirection_SelectedIndexChanged;
            //
            // panelNavigation
            //
            panelNavigation.Controls.Add(buttonPrevious);
            panelNavigation.Controls.Add(trackBarStep);
            panelNavigation.Controls.Add(buttonNext);
            panelNavigation.Controls.Add(labelStep);
            panelNavigation.Dock = DockStyle.Bottom;
            panelNavigation.Location = new Point(0, 710);
            panelNavigation.Name = "panelNavigation";
            panelNavigation.Size = new Size(1280, 50);
            panelNavigation.TabIndex = 1;
            //
            // buttonPrevious
            //
            buttonPrevious.Location = new Point(10, 8);
            buttonPrevious.Name = "buttonPrevious";
            buttonPrevious.Size = new Size(40, 30);
            buttonPrevious.TabIndex = 0;
            buttonPrevious.Text = "◀";
            buttonPrevious.UseVisualStyleBackColor = true;
            buttonPrevious.Click += buttonPrevious_Click;
            //
            // trackBarStep
            //
            trackBarStep.Anchor = AnchorStyles.Top | AnchorStyles.Left | AnchorStyles.Right;
            trackBarStep.LargeChange = 1;
            trackBarStep.Location = new Point(56, 4);
            trackBarStep.Maximum = 0;
            trackBarStep.Name = "trackBarStep";
            trackBarStep.Size = new Size(1060, 45);
            trackBarStep.TabIndex = 1;
            trackBarStep.ValueChanged += trackBarStep_ValueChanged;
            //
            // buttonNext
            //
            buttonNext.Anchor = AnchorStyles.Top | AnchorStyles.Right;
            buttonNext.Location = new Point(1122, 8);
            buttonNext.Name = "buttonNext";
            buttonNext.Size = new Size(40, 30);
            buttonNext.TabIndex = 2;
            buttonNext.Text = "▶";
            buttonNext.UseVisualStyleBackColor = true;
            buttonNext.Click += buttonNext_Click;
            //
            // labelStep
            //
            labelStep.Anchor = AnchorStyles.Top | AnchorStyles.Right;
            labelStep.Location = new Point(1170, 14);
            labelStep.Name = "labelStep";
            labelStep.Size = new Size(100, 20);
            labelStep.TabIndex = 3;
            labelStep.Text = "Krok - / -";
            //
            // panelRight
            //
            panelRight.Controls.Add(dataGridViewSteps);
            panelRight.Controls.Add(labelSteps);
            panelRight.Controls.Add(dataGridViewResults);
            panelRight.Controls.Add(labelResults);
            panelRight.Dock = DockStyle.Right;
            panelRight.Location = new Point(860, 0);
            panelRight.Name = "panelRight";
            panelRight.Padding = new Padding(6, 0, 6, 0);
            panelRight.Size = new Size(420, 710);
            panelRight.TabIndex = 2;
            //
            // labelResults
            //
            labelResults.Dock = DockStyle.Top;
            labelResults.Font = new Font("Segoe UI", 9F, FontStyle.Bold);
            labelResults.Location = new Point(6, 0);
            labelResults.Name = "labelResults";
            labelResults.Size = new Size(408, 30);
            labelResults.TabIndex = 0;
            labelResults.Text = "Wyniki (najbardziej podobny pogrubiony)";
            labelResults.TextAlign = ContentAlignment.MiddleLeft;
            //
            // dataGridViewResults
            //
            dataGridViewResults.AllowUserToAddRows = false;
            dataGridViewResults.AllowUserToDeleteRows = false;
            dataGridViewResults.AllowUserToResizeRows = false;
            dataGridViewResults.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill;
            dataGridViewResults.BackgroundColor = SystemColors.Window;
            dataGridViewResultsCellStyle.Font = new Font("Segoe UI", 9F);
            dataGridViewResults.DefaultCellStyle = dataGridViewResultsCellStyle;
            dataGridViewResults.ColumnHeadersHeightSizeMode = DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            dataGridViewResults.Dock = DockStyle.Top;
            dataGridViewResults.Location = new Point(6, 30);
            dataGridViewResults.Name = "dataGridViewResults";
            dataGridViewResults.ReadOnly = true;
            dataGridViewResults.RowHeadersVisible = false;
            dataGridViewResults.SelectionMode = DataGridViewSelectionMode.FullRowSelect;
            dataGridViewResults.Size = new Size(408, 110);
            dataGridViewResults.TabIndex = 1;
            dataGridViewResults.CellClick += dataGridViewResults_CellClick;
            //
            // labelSteps
            //
            labelSteps.Dock = DockStyle.Top;
            labelSteps.Font = new Font("Segoe UI", 9F, FontStyle.Bold);
            labelSteps.Location = new Point(6, 140);
            labelSteps.Name = "labelSteps";
            labelSteps.Size = new Size(408, 30);
            labelSteps.TabIndex = 2;
            labelSteps.Text = "Kroki miara_niepodobienstwa(BA, BB)";
            labelSteps.TextAlign = ContentAlignment.MiddleLeft;
            //
            // dataGridViewSteps
            //
            dataGridViewSteps.AllowUserToAddRows = false;
            dataGridViewSteps.AllowUserToDeleteRows = false;
            dataGridViewSteps.AllowUserToResizeRows = false;
            dataGridViewSteps.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill;
            dataGridViewSteps.BackgroundColor = SystemColors.Window;
            dataGridViewStepsCellStyle.Font = new Font("Segoe UI", 9F);
            dataGridViewSteps.DefaultCellStyle = dataGridViewStepsCellStyle;
            dataGridViewSteps.ColumnHeadersHeightSizeMode = DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            dataGridViewSteps.Dock = DockStyle.Fill;
            dataGridViewSteps.Location = new Point(6, 170);
            dataGridViewSteps.Name = "dataGridViewSteps";
            dataGridViewSteps.ReadOnly = true;
            dataGridViewSteps.RowHeadersVisible = false;
            dataGridViewSteps.SelectionMode = DataGridViewSelectionMode.FullRowSelect;
            dataGridViewSteps.Size = new Size(408, 540);
            dataGridViewSteps.TabIndex = 3;
            //
            // formsPlot
            //
            formsPlot.DisplayScale = 1F;
            formsPlot.Dock = DockStyle.Fill;
            formsPlot.Location = new Point(230, 0);
            formsPlot.Name = "formsPlot";
            formsPlot.Size = new Size(630, 710);
            formsPlot.TabIndex = 3;
            //
            // Form1
            //
            AutoScaleDimensions = new SizeF(7F, 15F);
            AutoScaleMode = AutoScaleMode.Font;
            ClientSize = new Size(1280, 760);
            Controls.Add(formsPlot);
            Controls.Add(panelRight);
            Controls.Add(panelSettings);
            Controls.Add(panelNavigation);
            MinimumSize = new Size(1000, 600);
            Name = "Form1";
            StartPosition = FormStartPosition.CenterScreen;
            Text = "Rozpoznawanie obrazów – zachłanne dopasowanie punktu";
            Shown += Form1_Shown;
            panelSettings.ResumeLayout(false);
            panelSettings.PerformLayout();
            panelNavigation.ResumeLayout(false);
            panelNavigation.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)trackBarStep).EndInit();
            panelRight.ResumeLayout(false);
            ((System.ComponentModel.ISupportInitialize)dataGridViewSteps).EndInit();
            ((System.ComponentModel.ISupportInitialize)dataGridViewResults).EndInit();
            ResumeLayout(false);
        }

        #endregion

        private Panel panelSettings;
        private Label labelTest;
        private ComboBox comboBoxTest;
        private Label labelMetric;
        private ComboBox comboBoxMetric;
        private Label labelVisualization;
        private Label labelPattern;
        private ComboBox comboBoxPattern;
        private Label labelDirection;
        private ComboBox comboBoxDirection;
        private Panel panelNavigation;
        private Button buttonPrevious;
        private TrackBar trackBarStep;
        private Button buttonNext;
        private Label labelStep;
        private Panel panelRight;
        private DataGridView dataGridViewSteps;
        private Label labelSteps;
        private DataGridView dataGridViewResults;
        private Label labelResults;
        private ScottPlot.WinForms.FormsPlot formsPlot;
    }
}
