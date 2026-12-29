namespace EightQueens
{
    public sealed class ChessBoardControl : UserControl
    {
        private const int BoardSize = 8;
        private readonly TableLayoutPanel _grid;
        private readonly Button[,] _squares = new Button[BoardSize, BoardSize];

        public ChessBoardControl()
        {
            _grid = new TableLayoutPanel
            {
                ColumnCount = BoardSize,
                RowCount = BoardSize,
                CellBorderStyle = TableLayoutPanelCellBorderStyle.Single,
                Margin = Padding.Empty,
                Padding = Padding.Empty
            };

            for (var index = 0; index < BoardSize; index++)
            {
                _grid.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 100F / BoardSize));
                _grid.RowStyles.Add(new RowStyle(SizeType.Percent, 100F / BoardSize));
            }

            for (var row = 0; row < BoardSize; row++)
            {
                for (var column = 0; column < BoardSize; column++)
                {
                    var square = new Button
                    {
                        Dock = DockStyle.Fill,
                        FlatStyle = FlatStyle.Flat,
                        Margin = Padding.Empty,
                        Padding = Padding.Empty,
                        UseVisualStyleBackColor = false,
                        BackColor = (row + column) % 2 == 0
                            ? Color.FromArgb(240, 217, 181)
                            : Color.FromArgb(181, 136, 99),
                        ForeColor = Color.FromArgb(50, 40, 30),
                        Font = new Font("Segoe UI Symbol", 28F, FontStyle.Regular, GraphicsUnit.Point),
                        Text = string.Empty,
                        AccessibleName = $"Row {row + 1}, column {column + 1}"
                    };
                    square.FlatAppearance.BorderSize = 0;
                    _squares[row, column] = square;
                    _grid.Controls.Add(square, column, row);
                }
            }

            Controls.Add(_grid);
            Resize += (_, _) => CenterSquareGrid();
        }

        public void SetQueen(int row, int column, bool visible)
        {
            if ((uint)row >= BoardSize)
            {
                throw new ArgumentOutOfRangeException(nameof(row));
            }

            if ((uint)column >= BoardSize)
            {
                throw new ArgumentOutOfRangeException(nameof(column));
            }

            _squares[row, column].Text = visible ? "♛" : string.Empty;
        }

        private void CenterSquareGrid()
        {
            var side = Math.Min(ClientSize.Width, ClientSize.Height);
            _grid.Size = new Size(side, side);
            _grid.Location = new Point((ClientSize.Width - side) / 2, (ClientSize.Height - side) / 2);
        }
    }
}
