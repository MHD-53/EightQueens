namespace EightQueens
{
    public sealed class ChessBoardControl : UserControl
    {
        private const int BoardSize = 8;
        private readonly bool[,] _queens = new bool[BoardSize, BoardSize];
        private int _hoveredRow = -1;
        private int _hoveredColumn = -1;

        public ChessBoardControl()
        {
            DoubleBuffered = true;
            ResizeRedraw = true;
            Cursor = Cursors.Default;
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

            _queens[row, column] = visible;
            Invalidate();
        }

        public bool TryGetSquare(Point location, out int row, out int column)
        {
            var squareSize = Math.Min(ClientSize.Width, ClientSize.Height) / BoardSize;
            var boardSide = squareSize * BoardSize;
            var left = (ClientSize.Width - boardSide) / 2;
            var top = (ClientSize.Height - boardSide) / 2;

            row = -1;
            column = -1;
            if (squareSize == 0 || location.X < left || location.X >= left + boardSide
                || location.Y < top || location.Y >= top + boardSide)
            {
                return false;
            }

            column = (location.X - left) / squareSize;
            row = (location.Y - top) / squareSize;
            return true;
        }

        protected override void OnMouseMove(MouseEventArgs e)
        {
            base.OnMouseMove(e);

            var isOverSquare = TryGetSquare(e.Location, out var row, out var column);
            SetHoveredSquare(isOverSquare ? row : -1, isOverSquare ? column : -1);
            Cursor = isOverSquare ? Cursors.Hand : Cursors.Default;
        }

        protected override void OnMouseLeave(EventArgs e)
        {
            base.OnMouseLeave(e);
            SetHoveredSquare(-1, -1);
            Cursor = Cursors.Default;
        }

        protected override void OnPaint(PaintEventArgs e)
        {
            base.OnPaint(e);

            var squareSize = Math.Min(ClientSize.Width, ClientSize.Height) / BoardSize;
            if (squareSize == 0)
            {
                return;
            }

            var boardSide = squareSize * BoardSize;
            var left = (ClientSize.Width - boardSide) / 2;
            var top = (ClientSize.Height - boardSide) / 2;
            var lightSquare = Color.FromArgb(240, 217, 181);
            var darkSquare = Color.FromArgb(181, 136, 99);
            using var queenFont = new Font("Segoe UI Symbol", Math.Max(1, squareSize * 0.65F), FontStyle.Regular, GraphicsUnit.Pixel);
            var hoverBorderWidth = Math.Min(3F * DeviceDpi / 96F, squareSize);
            using var hoverPen = new Pen(Color.FromArgb(25, 30, 40), hoverBorderWidth);

            for (var row = 0; row < BoardSize; row++)
            {
                for (var column = 0; column < BoardSize; column++)
                {
                    var square = new Rectangle(
                        left + column * squareSize,
                        top + row * squareSize,
                        squareSize,
                        squareSize);
                    using var brush = new SolidBrush((row + column) % 2 == 0 ? lightSquare : darkSquare);
                    e.Graphics.FillRectangle(brush, square);

                    if (_queens[row, column])
                    {
                        TextRenderer.DrawText(
                            e.Graphics,
                            "♛",
                            queenFont,
                            square,
                            Color.FromArgb(50, 40, 30),
                            TextFormatFlags.HorizontalCenter | TextFormatFlags.VerticalCenter | TextFormatFlags.NoPadding);
                    }

                    if (row == _hoveredRow && column == _hoveredColumn)
                    {
                        var inset = hoverBorderWidth / 2F;
                        e.Graphics.DrawRectangle(
                            hoverPen,
                            square.X + inset,
                            square.Y + inset,
                            square.Width - hoverBorderWidth,
                            square.Height - hoverBorderWidth);
                    }
                }
            }

            using var gridPen = new Pen(Color.FromArgb(50, 40, 30));
            for (var index = 0; index <= BoardSize; index++)
            {
                var offset = index * squareSize;
                e.Graphics.DrawLine(gridPen, left + offset, top, left + offset, top + boardSide);
                e.Graphics.DrawLine(gridPen, left, top + offset, left + boardSide, top + offset);
            }
        }

        private void SetHoveredSquare(int row, int column)
        {
            if (_hoveredRow == row && _hoveredColumn == column)
            {
                return;
            }

            InvalidateSquare(_hoveredRow, _hoveredColumn);
            _hoveredRow = row;
            _hoveredColumn = column;
            InvalidateSquare(_hoveredRow, _hoveredColumn);
        }

        private void InvalidateSquare(int row, int column)
        {
            if ((uint)row < BoardSize && (uint)column < BoardSize)
            {
                var squareSize = Math.Min(ClientSize.Width, ClientSize.Height) / BoardSize;
                if (squareSize > 0)
                {
                    var boardSide = squareSize * BoardSize;
                    var left = (ClientSize.Width - boardSide) / 2;
                    var top = (ClientSize.Height - boardSide) / 2;
                    Invalidate(new Rectangle(
                        left + column * squareSize,
                        top + row * squareSize,
                        squareSize,
                        squareSize));
                }
            }
        }
    }
}
