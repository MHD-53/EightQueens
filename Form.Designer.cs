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
        private Button resetButton = null!;
        private ChessBoardControl chessBoard = null!;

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
            queensLabel = new Label();
            showThreatenedCheckBox = new CheckBox();
            resetButton = new Button();
            chessBoard = new ChessBoardControl();
            var darkBackground = Color.FromArgb(30, 30, 30);
            var lightText = Color.FromArgb(224, 224, 224);

            AutoScaleMode = AutoScaleMode.Font;
            ClientSize = new Size(860, 820);
            MinimumSize = new Size(700, 700);
            Text = "Eight Queens";
            BackColor = darkBackground;
            ForeColor = lightText;

            layout.ColumnCount = 1;
            layout.RowCount = 2;
            layout.Dock = DockStyle.Fill;
            layout.Padding = new Padding(12);
            layout.BackColor = darkBackground;
            layout.RowStyles.Add(new RowStyle(SizeType.AutoSize));
            layout.RowStyles.Add(new RowStyle(SizeType.Percent, 100F));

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
            showThreatenedCheckBox.Checked = true;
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

            toolbar.Controls.Add(queensLabel);
            toolbar.Controls.Add(showThreatenedCheckBox);
            toolbar.Controls.Add(resetButton);

            chessBoard.Dock = DockStyle.Fill;
            layout.Controls.Add(toolbar, 0, 0);
            layout.Controls.Add(chessBoard, 0, 1);
            Controls.Add(layout);
        }

        #endregion
    }
}
