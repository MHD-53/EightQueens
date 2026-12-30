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
            BackColor = Color.FromArgb(30, 30, 30);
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
            var layout = GetBoardLayout();
            var boardSide = layout.SquareSize * BoardSize;

            row = -1;
            column = -1;
            if (layout.SquareSize == 0 || location.X < layout.Left || location.X >= layout.Left + boardSide
                || location.Y < layout.Top || location.Y >= layout.Top + boardSide)
            {
                return false;
            }

            column = (location.X - layout.Left) / layout.SquareSize;
            row = (location.Y - layout.Top) / layout.SquareSize;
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

            var layout = GetBoardLayout();
            if (layout.SquareSize == 0)
            {
                return;
            }

            var squareSize = layout.SquareSize;
            var boardSide = squareSize * BoardSize;
            var lightSquare = Color.FromArgb(240, 217, 181);
            var darkSquare = Color.FromArgb(181, 136, 99);
            using var queenFont = new Font("Segoe UI Symbol", Math.Max(1, squareSize * 0.65F), FontStyle.Regular, GraphicsUnit.Pixel);
            using var coordinateFont = new Font("Segoe UI", layout.FontSize, FontStyle.Regular, GraphicsUnit.Pixel);
            var hoverBorderWidth = Math.Min(3F * DeviceDpi / 96F, squareSize);
            using var hoverPen = new Pen(Color.FromArgb(25, 30, 40), hoverBorderWidth);

            for (var row = 0; row < BoardSize; row++)
            {
                for (var column = 0; column < BoardSize; column++)
                {
                    var square = new Rectangle(
                        layout.Left + column * squareSize,
                        layout.Top + row * squareSize,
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
                e.Graphics.DrawLine(gridPen, layout.Left + offset, layout.Top, layout.Left + offset, layout.Top + boardSide);
                e.Graphics.DrawLine(gridPen, layout.Left, layout.Top + offset, layout.Left + boardSide, layout.Top + offset);
            }

            var coordinateColor = Color.FromArgb(224, 224, 224);
            var textFlags = TextFormatFlags.HorizontalCenter | TextFormatFlags.VerticalCenter | TextFormatFlags.NoPadding;
            for (var index = 0; index < BoardSize; index++)
            {
                var rowBounds = new Rectangle(
                    layout.Left - layout.RankMargin,
                    layout.Top + index * squareSize,
                    layout.RankMargin,
                    squareSize);
                TextRenderer.DrawText(e.Graphics, (BoardSize - index).ToString(), coordinateFont, rowBounds, coordinateColor, textFlags);

                var fileBounds = new Rectangle(
                    layout.Left + index * squareSize,
                    layout.Top + boardSide,
                    squareSize,
                    layout.FileMargin);
                TextRenderer.DrawText(e.Graphics, ((char)('a' + index)).ToString(), coordinateFont, fileBounds, coordinateColor, textFlags);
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
                var layout = GetBoardLayout();
                if (layout.SquareSize > 0)
                {
                    Invalidate(new Rectangle(
                        layout.Left + column * layout.SquareSize,
                        layout.Top + row * layout.SquareSize,
                        layout.SquareSize,
                        layout.SquareSize));
                }
            }
        }

        private (int SquareSize, int Left, int Top, int RankMargin, int FileMargin, float FontSize) GetBoardLayout()
        {
            var low = 0;
            var high = Math.Min(ClientSize.Width, ClientSize.Height) / BoardSize;
            var squareSize = 0;

            while (low <= high)
            {
                var candidate = low + (high - low) / 2;
                var (margin, _) = GetCoordinateMetrics(candidate);
                var sideWithMargin = candidate * BoardSize + margin;
                if (sideWithMargin <= ClientSize.Width && sideWithMargin <= ClientSize.Height)
                {
                    squareSize = candidate;
                    low = candidate + 1;
                }
                else
                {
                    high = candidate - 1;
                }
            }

            var (coordinateMargin, fontSize) = GetCoordinateMetrics(squareSize);
            var boardSide = squareSize * BoardSize;
            var left = (ClientSize.Width - boardSide - coordinateMargin) / 2 + coordinateMargin;
            var top = (ClientSize.Height - boardSide - coordinateMargin) / 2;
            return (squareSize, left, top, coordinateMargin, coordinateMargin, fontSize);
        }

        private static (int Margin, float FontSize) GetCoordinateMetrics(int squareSize)
        {
            if (squareSize == 0)
            {
                return (0, 0);
            }

            var fontSize = Math.Max(1F, squareSize * 0.16F);
            var gap = Math.Max(1, (int)Math.Ceiling(squareSize * 0.08F));
            var margin = (int)Math.Ceiling(fontSize * 1.5F) + gap;
            return (margin, fontSize);
        }
    }
}
