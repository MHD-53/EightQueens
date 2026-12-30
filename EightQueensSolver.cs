namespace EightQueens
{
    public enum EightQueensSolverStepType
    {
        Try,
        Reject,
        Place,
        Backtrack,
        Solution,
        NoSolution
    }

    public enum QueenRejectionReason
    {
        Column,
        Diagonal
    }

    public readonly record struct QueenPosition(int Rank, char File);

    public sealed record EightQueensSolverStep(
        EightQueensSolverStepType Type,
        int Rank,
        char File,
        int Depth,
        QueenRejectionReason? RejectionReason = null,
        QueenPosition? CausedBy = null);

    public sealed class EightQueensSolver
    {
        private const int BoardSize = 8;
        private const char FirstFile = 'a';

        public IEnumerable<EightQueensSolverStep> Solve(IEnumerable<QueenPosition>? prePlacedQueens = null)
        {
            var fixedFiles = new char[BoardSize + 1];
            var isFixed = new bool[BoardSize + 1];

            if (prePlacedQueens is not null)
            {
                foreach (var queen in prePlacedQueens)
                {
                    ValidatePosition(queen);
                    if (isFixed[queen.Rank])
                    {
                        yield return NoSolution();
                        yield break;
                    }

                    fixedFiles[queen.Rank] = queen.File;
                    isFixed[queen.Rank] = true;
                }
            }

            for (var rank = BoardSize; rank >= 1; rank--)
            {
                if (!isFixed[rank])
                {
                    continue;
                }

                for (var causingRank = BoardSize; causingRank > rank; causingRank--)
                {
                    if (!isFixed[causingRank])
                    {
                        continue;
                    }

                    var reason = GetRejectionReason(rank, fixedFiles[rank], causingRank, fixedFiles[causingRank]);
                    if (reason is null)
                    {
                        continue;
                    }

                    var queen = new QueenPosition(rank, fixedFiles[rank]);
                    yield return new EightQueensSolverStep(
                        EightQueensSolverStepType.Try,
                        queen.Rank,
                        queen.File,
                        BoardSize - rank);
                    yield return new EightQueensSolverStep(
                        EightQueensSolverStepType.Reject,
                        queen.Rank,
                        queen.File,
                        BoardSize - rank,
                        reason,
                        new QueenPosition(causingRank, fixedFiles[causingRank]));
                    yield return NoSolution();
                    yield break;
                }
            }

            var context = new SearchContext(fixedFiles, isFixed);
            foreach (var step in Search(context, BoardSize, 0))
            {
                if (step.Type == EightQueensSolverStepType.Solution)
                {
                    context.FoundSolution = true;
                }

                yield return step;
            }

            if (!context.FoundSolution)
            {
                yield return NoSolution();
            }
        }

        private static IEnumerable<EightQueensSolverStep> Search(SearchContext context, int rank, int depth)
        {
            if (rank == 0)
            {
                yield return new EightQueensSolverStep(
                    EightQueensSolverStepType.Solution,
                    0,
                    '\0',
                    depth);
                yield break;
            }

            var firstFile = context.IsFixed[rank] ? context.Files[rank] : FirstFile;
            var lastFile = context.IsFixed[rank] ? context.Files[rank] : (char)(FirstFile + BoardSize - 1);

            for (var file = firstFile; file <= lastFile; file++)
            {
                yield return new EightQueensSolverStep(EightQueensSolverStepType.Try, rank, file, depth);

                var (reason, causingQueen) = FindConflict(context, rank, file);
                if (reason is not null)
                {
                    yield return new EightQueensSolverStep(
                        EightQueensSolverStepType.Reject,
                        rank,
                        file,
                        depth,
                        reason,
                        causingQueen);
                    continue;
                }

                context.Files[rank] = file;
                context.IsPlaced[rank] = true;
                yield return new EightQueensSolverStep(EightQueensSolverStepType.Place, rank, file, depth);

                foreach (var step in Search(context, rank - 1, depth + 1))
                {
                    yield return step;
                }

                if (!context.IsFixed[rank])
                {
                    context.Files[rank] = '\0';
                    context.IsPlaced[rank] = false;
                    yield return new EightQueensSolverStep(EightQueensSolverStepType.Backtrack, rank, file, depth);
                }
            }
        }

        private static (QueenRejectionReason? Reason, QueenPosition? CausingQueen) FindConflict(
            SearchContext context,
            int rank,
            char file)
        {
            for (var causingRank = BoardSize; causingRank >= 1; causingRank--)
            {
                if (causingRank == rank || !context.IsPlaced[causingRank])
                {
                    continue;
                }

                var reason = GetRejectionReason(rank, file, causingRank, context.Files[causingRank]);
                if (reason is not null)
                {
                    return (reason, new QueenPosition(causingRank, context.Files[causingRank]));
                }
            }

            return (null, null);
        }

        private static QueenRejectionReason? GetRejectionReason(int rank, char file, int otherRank, char otherFile)
        {
            if (file == otherFile)
            {
                return QueenRejectionReason.Column;
            }

            return Math.Abs(rank - otherRank) == Math.Abs(file - otherFile)
                ? QueenRejectionReason.Diagonal
                : null;
        }

        private static void ValidatePosition(QueenPosition queen)
        {
            if (queen.Rank < 1 || queen.Rank > BoardSize)
            {
                throw new ArgumentOutOfRangeException(nameof(queen), "Rank must be between 1 and 8.");
            }

            if (queen.File < FirstFile || queen.File >= FirstFile + BoardSize)
            {
                throw new ArgumentOutOfRangeException(nameof(queen), "File must be between 'a' and 'h'.");
            }
        }

        private static EightQueensSolverStep NoSolution()
        {
            return new EightQueensSolverStep(EightQueensSolverStepType.NoSolution, 0, '\0', 0);
        }

        private sealed class SearchContext(char[] fixedFiles, bool[] isFixed)
        {
            public char[] Files { get; } = (char[])fixedFiles.Clone();
            public bool[] IsPlaced { get; } = (bool[])isFixed.Clone();
            public bool[] IsFixed { get; } = (bool[])isFixed.Clone();
            public bool FoundSolution { get; set; }
        }
    }
}
