namespace EightQueens
{
    public sealed class ChessBoardControl : UserControl
    {
        private const int BoardSize = EightQueensGame.BoardSize;
        private EightQueensGame? _game;
        private bool _showThreatenedSquares;
        private readonly bool[,] _explanationQueens = new bool[BoardSize, BoardSize];
        private readonly bool[,] _explanationAttackers = new bool[BoardSize, BoardSize];
        private readonly bool[,] _explanationFixedQueens = new bool[BoardSize, BoardSize];
        private bool _explanationMode;
        private EightQueensSolverStep? _explanationStep;
        private int _hoveredRow = -1;
        private int _hoveredColumn = -1;

        public ChessBoardControl()
        {
            DoubleBuffered = true;
            ResizeRedraw = true;
            BackColor = Color.FromArgb(30, 30, 30);
            Cursor = Cursors.Default;
        }

        public event Action<int, int>? SquareClicked;

        public void SetGameState(EightQueensGame game, bool showThreatenedSquares)
        {
            ArgumentNullException.ThrowIfNull(game);
            _explanationMode = false;
            _explanationStep = null;
            Array.Clear(_explanationAttackers, 0, _explanationAttackers.Length);
            Array.Clear(_explanationFixedQueens, 0, _explanationFixedQueens.Length);
            _game = game;
            _showThreatenedSquares = showThreatenedSquares;
            Invalidate();
        }

        public void SetExplanationState(
            IEnumerable<QueenPosition> queens,
            EightQueensSolverStep? step,
            IEnumerable<QueenPosition>? attackers = null,
            IEnumerable<QueenPosition>? fixedQueens = null)
        {
            ArgumentNullException.ThrowIfNull(queens);
            _explanationMode = true;
            _game = null;
            _explanationStep = step;
            Array.Clear(_explanationQueens, 0, _explanationQueens.Length);
            Array.Clear(_explanationAttackers, 0, _explanationAttackers.Length);
            Array.Clear(_explanationFixedQueens, 0, _explanationFixedQueens.Length);

            foreach (var queen in queens)
            {
                _explanationQueens[EightQueensGame.BoardSize - queen.Rank, queen.File - 'a'] = true;
            }

            if (attackers is not null)
            {
                foreach (var attacker in attackers)
                {
                    _explanationAttackers[EightQueensGame.BoardSize - attacker.Rank, attacker.File - 'a'] = true;
                }
            }

            if (fixedQueens is not null)
            {
                foreach (var queen in fixedQueens)
                {
                    _explanationFixedQueens[EightQueensGame.BoardSize - queen.Rank, queen.File - 'a'] = true;
                }
            }

            Invalidate();
        }

        public void ExitExplanationMode()
        {
            _explanationMode = false;
            _explanationStep = null;
            Array.Clear(_explanationQueens, 0, _explanationQueens.Length);
            Array.Clear(_explanationAttackers, 0, _explanationAttackers.Length);
            Array.Clear(_explanationFixedQueens, 0, _explanationFixedQueens.Length);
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

        protected override void OnMouseClick(MouseEventArgs e)
        {
            base.OnMouseClick(e);

            if (!_explanationMode && e.Button == MouseButtons.Left && TryGetSquare(e.Location, out var row, out var column))
            {
                SquareClicked?.Invoke(row, column);
            }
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
            var game = _game;
            var explanationStep = _explanationStep;
            using var queenFont = new Font("Segoe UI Symbol", Math.Max(1, squareSize * 0.65F), FontStyle.Regular, GraphicsUnit.Pixel);
            using var coordinateFont = new Font("Segoe UI", layout.FontSize, FontStyle.Regular, GraphicsUnit.Pixel);
            var hoverBorderWidth = Math.Min(3F * DeviceDpi / 96F, squareSize);
            using var hoverPen = new Pen(Color.FromArgb(25, 30, 40), hoverBorderWidth);
            using var threatBrush = new SolidBrush(Color.FromArgb(85, 65, 135, 220));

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

                    if (_showThreatenedSquares && game?.IsThreatened(row, column) == true)
                    {
                        e.Graphics.FillRectangle(threatBrush, square);
                    }

                    var explanationSquare = EightQueensGame.BoardSize - row == explanationStep?.Rank
                        && (char)('a' + column) == explanationStep?.File;
                    if (_explanationMode && explanationSquare)
                    {
                        var highlight = explanationStep!.Type switch
                        {
                            EightQueensSolverStepType.Try => Color.FromArgb(80, 255, 220, 40),
                            EightQueensSolverStepType.Reject => Color.FromArgb(115, 255, 45, 45),
                            EightQueensSolverStepType.Place => Color.FromArgb(85, 45, 200, 90),
                            EightQueensSolverStepType.Backtrack => Color.FromArgb(100, 255, 150, 35),
                            _ => Color.Transparent
                        };

                        if (highlight.A > 0)
                        {
                            using var explanationBrush = new SolidBrush(highlight);
                            e.Graphics.FillRectangle(explanationBrush, square);
                        }
                    }

                    var hasQueen = _explanationMode
                        ? _explanationQueens[row, column]
                        : game?.IsQueenAt(row, column) == true;
                    if (hasQueen)
                    {
                        var isFixedQueen = _explanationMode && _explanationFixedQueens[row, column];
                        var queenColor = isFixedQueen
                            ? Color.FromArgb(0, 90, 175)
                            : !_explanationMode && game?.IsConflictingQueen(row, column) == true
                                ? Color.FromArgb(255, 35, 35)
                                : Color.FromArgb(20, 20, 20);
                        TextRenderer.DrawText(
                            e.Graphics,
                            "♛",
                            queenFont,
                            square,
                            queenColor,
                            TextFormatFlags.HorizontalCenter | TextFormatFlags.VerticalCenter | TextFormatFlags.NoPadding);
                    }

                    if (_explanationMode && _explanationFixedQueens[row, column])
                    {
                        using var fixedQueenPen = new Pen(Color.FromArgb(0, 90, 175), Math.Max(2F, hoverBorderWidth));
                        var inset = fixedQueenPen.Width / 2F;
                        e.Graphics.DrawRectangle(
                            fixedQueenPen,
                            square.X + inset,
                            square.Y + inset,
                            square.Width - fixedQueenPen.Width,
                            square.Height - fixedQueenPen.Width);
                    }

                    if (_explanationMode && _explanationAttackers[row, column])
                    {
                        using var causePen = new Pen(Color.FromArgb(185, 65, 210), Math.Max(2F, hoverBorderWidth));
                        var inset = causePen.Width / 2F;
                        e.Graphics.DrawRectangle(
                            causePen,
                            square.X + inset,
                            square.Y + inset,
                            square.Width - causePen.Width,
                            square.Height - causePen.Width);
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
