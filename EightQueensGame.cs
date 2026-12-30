namespace EightQueens
{
    public sealed class EightQueensGame
    {
        public const int BoardSize = 8;

        private readonly bool[,] _queens = new bool[BoardSize, BoardSize];

        public int QueenCount { get; private set; }

        public bool ToggleQueen(int row, int column)
        {
            ValidateSquare(row, column);

            if (_queens[row, column])
            {
                _queens[row, column] = false;
                QueenCount--;
                return true;
            }

            if (QueenCount == BoardSize)
            {
                return false;
            }

            _queens[row, column] = true;
            QueenCount++;
            return true;
        }

        public bool IsQueenAt(int row, int column)
        {
            ValidateSquare(row, column);
            return _queens[row, column];
        }

        public bool IsThreatened(int row, int column)
        {
            ValidateSquare(row, column);
            return IsAttackedByAnotherQueen(row, column);
        }

        public bool IsConflictingQueen(int row, int column)
        {
            ValidateSquare(row, column);
            return _queens[row, column] && IsAttackedByAnotherQueen(row, column);
        }

        public bool IsWinningPosition
        {
            get
            {
                if (QueenCount != BoardSize)
                {
                    return false;
                }

                for (var row = 0; row < BoardSize; row++)
                {
                    for (var column = 0; column < BoardSize; column++)
                    {
                        if (IsConflictingQueen(row, column))
                        {
                            return false;
                        }
                    }
                }

                return true;
            }
        }

        public void Reset()
        {
            Array.Clear(_queens, 0, _queens.Length);
            QueenCount = 0;
        }

        private bool IsAttackedByAnotherQueen(int row, int column)
        {
            for (var queenRow = 0; queenRow < BoardSize; queenRow++)
            {
                for (var queenColumn = 0; queenColumn < BoardSize; queenColumn++)
                {
                    if (!_queens[queenRow, queenColumn]
                        || (queenRow == row && queenColumn == column))
                    {
                        continue;
                    }

                    if (queenRow == row
                        || queenColumn == column
                        || Math.Abs(queenRow - row) == Math.Abs(queenColumn - column))
                    {
                        return true;
                    }
                }
            }

            return false;
        }

        private static void ValidateSquare(int row, int column)
        {
            if ((uint)row >= BoardSize)
            {
                throw new ArgumentOutOfRangeException(nameof(row));
            }

            if ((uint)column >= BoardSize)
            {
                throw new ArgumentOutOfRangeException(nameof(column));
            }
        }
    }
}
