namespace EightQueens
{
    partial class Form
    {
        /// <summary>
        ///  Required designer variable.
        /// </summary>
        private System.ComponentModel.IContainer components = null;
        private Label queensLabel = null!;
        private CheckBox showThreatenedCheckBox = null!;
        private ThemeButton resetButton = null!;
        private ChessBoardControl chessBoard = null!;
        private ThemeButton explainSolutionButton = null!;
        private ThemeButton solveFromMyQueensButton = null!;
        private ThemeButton nextStepButton = null!;
        private ThemeButton nextSolutionButton = null!;
        private ThemeButton playPauseButton = null!;
        private TrackBar speedTrackBar = null!;
        private ThemeButton exitExplanationButton = null!;
        private Label stepProgressLabel = null!;
        private Label explanationTextLabel = null!;
        private TableLayoutPanel explanationPanel = null!;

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
            components = new System.ComponentModel.Container();
            var layout = new TableLayoutPanel();
            var toolbar = new FlowLayoutPanel();
            var explanationToolbar = new FlowLayoutPanel();
            queensLabel = new Label();
            showThreatenedCheckBox = new CheckBox();
            resetButton = new ThemeButton();
            chessBoard = new ChessBoardControl();
            explainSolutionButton = new ThemeButton();
            solveFromMyQueensButton = new ThemeButton();
            nextStepButton = new ThemeButton();
            nextSolutionButton = new ThemeButton();
            playPauseButton = new ThemeButton();
            speedTrackBar = new TrackBar();
            exitExplanationButton = new ThemeButton();
            stepProgressLabel = new Label();
            explanationTextLabel = new Label();
            explanationPanel = new TableLayoutPanel();
            var darkBackground = Color.FromArgb(30, 30, 30);
            var lightText = Color.FromArgb(224, 224, 224);

            AutoScaleMode = AutoScaleMode.Font;
            ClientSize = new Size(860, 820);
            Text = "Eight Queens";
            BackColor = darkBackground;
            ForeColor = lightText;

            layout.ColumnCount = 1;
            layout.RowCount = 3;
            layout.Dock = DockStyle.Fill;
            layout.Padding = new Padding(12);
            layout.BackColor = darkBackground;
            layout.RowStyles.Add(new RowStyle(SizeType.AutoSize));
            layout.RowStyles.Add(new RowStyle(SizeType.Percent, 100F));
            layout.RowStyles.Add(new RowStyle(SizeType.AutoSize));

            toolbar.AutoSize = true;
            toolbar.Dock = DockStyle.Fill;
            toolbar.FlowDirection = FlowDirection.LeftToRight;
            toolbar.WrapContents = false;
            toolbar.Margin = Padding.Empty;
            toolbar.Padding = new Padding(0, 0, 0, 12);
            toolbar.BackColor = darkBackground;

            queensLabel.AutoSize = true;
            queensLabel.Text = "Queens: 0 / 8";
            queensLabel.Font = new Font(Font, FontStyle.Bold);
            queensLabel.Margin = new Padding(0, 8, 24, 0);
            queensLabel.BackColor = darkBackground;
            queensLabel.ForeColor = lightText;

            showThreatenedCheckBox.AutoSize = true;
            showThreatenedCheckBox.Checked = false;
            showThreatenedCheckBox.Text = "Show threatened squares";
            showThreatenedCheckBox.Margin = new Padding(0, 10, 24, 0);
            showThreatenedCheckBox.BackColor = darkBackground;
            showThreatenedCheckBox.ForeColor = lightText;
            showThreatenedCheckBox.UseVisualStyleBackColor = false;

            resetButton.AutoSize = false;
            resetButton.Size = new Size(100, 36);
            resetButton.Text = "Reset";
            resetButton.FlatStyle = FlatStyle.Flat;
            resetButton.BackColor = Color.FromArgb(45, 45, 45);
            resetButton.ForeColor = lightText;
            resetButton.FlatAppearance.BorderColor = Color.FromArgb(85, 85, 85);
            resetButton.UseVisualStyleBackColor = false;
            resetButton.Margin = Padding.Empty;

            explainSolutionButton.AutoSize = false;
            explainSolutionButton.Size = new Size(140, 36);
            explainSolutionButton.Text = "Explain Solution";
            explainSolutionButton.FlatStyle = FlatStyle.Flat;
            explainSolutionButton.BackColor = Color.FromArgb(45, 45, 45);
            explainSolutionButton.ForeColor = lightText;
            explainSolutionButton.FlatAppearance.BorderColor = Color.FromArgb(85, 85, 85);
            explainSolutionButton.UseVisualStyleBackColor = false;
            explainSolutionButton.Margin = Padding.Empty;

            solveFromMyQueensButton.AutoSize = false;
            solveFromMyQueensButton.Size = new Size(180, 36);
            solveFromMyQueensButton.Text = "Solve From My Queens";
            solveFromMyQueensButton.FlatStyle = FlatStyle.Flat;
            solveFromMyQueensButton.BackColor = Color.FromArgb(45, 45, 45);
            solveFromMyQueensButton.ForeColor = lightText;
            solveFromMyQueensButton.FlatAppearance.BorderColor = Color.FromArgb(85, 85, 85);
            solveFromMyQueensButton.UseVisualStyleBackColor = false;
            solveFromMyQueensButton.Margin = Padding.Empty;

            toolbar.Controls.Add(queensLabel);
            toolbar.Controls.Add(showThreatenedCheckBox);
            toolbar.Controls.Add(resetButton);
            toolbar.Controls.Add(explainSolutionButton);
            toolbar.Controls.Add(solveFromMyQueensButton);
            var toolbarWidth = toolbar.GetPreferredSize(Size.Empty).Width;
            toolbar.AutoSize = false;
            layout.RowStyles[0] = new RowStyle(SizeType.Absolute, toolbar.GetPreferredSize(Size.Empty).Height);

            chessBoard.Dock = DockStyle.Fill;
            explanationPanel.AutoSize = false;
            explanationPanel.Dock = DockStyle.Top;
            explanationPanel.ColumnCount = 1;
            explanationPanel.RowCount = 2;
            explanationPanel.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 100F));
            explanationPanel.RowStyles.Add(new RowStyle(SizeType.Absolute, Font.Height * 2 + 12));
            explanationPanel.Padding = Padding.Empty;
            explanationPanel.BackColor = darkBackground;
            explanationPanel.Visible = false;

            explanationToolbar.AutoSize = false;
            explanationToolbar.Dock = DockStyle.Fill;
            explanationToolbar.FlowDirection = FlowDirection.LeftToRight;
            explanationToolbar.WrapContents = false;
            explanationToolbar.Margin = Padding.Empty;
            explanationToolbar.Padding = new Padding(0, 0, 0, 4);
            explanationToolbar.BackColor = darkBackground;

            nextStepButton.AutoSize = false;
            nextStepButton.Size = new Size(100, 32);
            nextStepButton.Text = "Next Step";
            nextStepButton.FlatStyle = FlatStyle.Flat;
            nextStepButton.BackColor = Color.FromArgb(45, 45, 45);
            nextStepButton.ForeColor = lightText;
            nextStepButton.FlatAppearance.BorderColor = Color.FromArgb(85, 85, 85);
            nextStepButton.UseVisualStyleBackColor = false;
            nextStepButton.Margin = new Padding(0, 0, 8, 0);

            nextSolutionButton.AutoSize = false;
            nextSolutionButton.Size = new Size(120, 32);
            nextSolutionButton.Text = "Next Solution";
            nextSolutionButton.FlatStyle = FlatStyle.Flat;
            nextSolutionButton.BackColor = Color.FromArgb(45, 45, 45);
            nextSolutionButton.ForeColor = lightText;
            nextSolutionButton.FlatAppearance.BorderColor = Color.FromArgb(85, 85, 85);
            nextSolutionButton.UseVisualStyleBackColor = false;
            nextSolutionButton.Margin = new Padding(0, 0, 8, 0);
            nextSolutionButton.Enabled = false;

            playPauseButton.AutoSize = false;
            playPauseButton.Size = new Size(100, 32);
            playPauseButton.Text = "Play";
            playPauseButton.FlatStyle = FlatStyle.Flat;
            playPauseButton.BackColor = Color.FromArgb(45, 45, 45);
            playPauseButton.ForeColor = lightText;
            playPauseButton.FlatAppearance.BorderColor = Color.FromArgb(85, 85, 85);
            playPauseButton.UseVisualStyleBackColor = false;
            playPauseButton.Margin = new Padding(0, 0, 8, 0);

            stepProgressLabel.AutoSize = false;
            stepProgressLabel.Size = new Size(140, 32);
            stepProgressLabel.Text = "Step 0 of 0";
            stepProgressLabel.ForeColor = lightText;
            stepProgressLabel.TextAlign = ContentAlignment.MiddleLeft;
            stepProgressLabel.Margin = new Padding(0, 0, 12, 0);

            var speedLabel = new Label
            {
                AutoSize = true,
                Text = "Speed",
                ForeColor = lightText,
                Margin = new Padding(0, 8, 4, 0)
            };
            speedTrackBar.Minimum = 100;
            speedTrackBar.Maximum = 2000;
            speedTrackBar.Value = 700;
            speedTrackBar.TickFrequency = 300;
            speedTrackBar.SmallChange = 100;
            speedTrackBar.LargeChange = 300;
            speedTrackBar.Width = 150;
            speedTrackBar.Height = 32;
            speedTrackBar.BackColor = darkBackground;
            speedTrackBar.Margin = new Padding(0, 0, 8, 0);

            exitExplanationButton.AutoSize = false;
            exitExplanationButton.Size = new Size(130, 32);
            exitExplanationButton.Text = "Exit Explanation";
            exitExplanationButton.FlatStyle = FlatStyle.Flat;
            exitExplanationButton.BackColor = Color.FromArgb(45, 45, 45);
            exitExplanationButton.ForeColor = lightText;
            exitExplanationButton.FlatAppearance.BorderColor = Color.FromArgb(85, 85, 85);
            exitExplanationButton.UseVisualStyleBackColor = false;
            exitExplanationButton.Margin = Padding.Empty;

            explanationToolbar.Controls.Add(nextStepButton);
            explanationToolbar.Controls.Add(nextSolutionButton);
            explanationToolbar.Controls.Add(playPauseButton);
            explanationToolbar.Controls.Add(stepProgressLabel);
            explanationToolbar.Controls.Add(speedLabel);
            explanationToolbar.Controls.Add(speedTrackBar);
            explanationToolbar.Controls.Add(exitExplanationButton);

            explanationTextLabel.ForeColor = lightText;
            explanationTextLabel.BackColor = darkBackground;
            explanationTextLabel.Dock = DockStyle.Fill;
            explanationTextLabel.AutoSize = false;
            explanationTextLabel.TextAlign = ContentAlignment.MiddleLeft;
            explanationTextLabel.Margin = Padding.Empty;
            // Fixed footer height: two lines of text plus one row of controls.
            var controlsSize = explanationToolbar.GetPreferredSize(Size.Empty);
            explanationPanel.RowStyles.Add(new RowStyle(SizeType.Absolute, controlsSize.Height));
            explanationPanel.Height = Font.Height * 2 + 12 + controlsSize.Height;
            explanationPanel.Margin = Padding.Empty;

            // Keep the window wide enough for the controls to fit on one row.
            var neededWidth = SizeFromClientSize(new Size(Math.Max(controlsSize.Width, toolbarWidth) + layout.Padding.Horizontal, 0)).Width;
            MinimumSize = new Size(Math.Max(700, neededWidth), 700);

            explanationPanel.Controls.Add(explanationTextLabel, 0, 0);
            explanationPanel.Controls.Add(explanationToolbar, 0, 1);

            layout.Controls.Add(toolbar, 0, 0);
            layout.Controls.Add(chessBoard, 0, 1);
            layout.Controls.Add(explanationPanel, 0, 2);
            Controls.Add(layout);
        }

        #endregion
    }
}
