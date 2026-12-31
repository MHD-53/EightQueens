using System.Runtime.InteropServices;

namespace EightQueens
{
    public partial class Form : System.Windows.Forms.Form
    {
        private const int TotalSolutionCount = 92;
        private const int DwmwaUseImmersiveDarkMode = 20;
        private const int DwmwaUseImmersiveDarkModeBefore20H1 = 19;
        private readonly EightQueensGame _game = new();
        private readonly Dictionary<int, char> _explanationQueens = new();
        private readonly HashSet<QueenPosition> _fixedExplanationQueens = new();
        private List<EightQueensSolverStep> _explanationSteps = new();
        private IEnumerator<EightQueensSolverStep>? _solverSteps;
        private System.Windows.Forms.Timer _explanationTimer = null!;
        private int _currentExplanationStep = -1;
        private int _completedExplanationSteps;
        private int _solutionCount;
        private int _totalSolutionCount = TotalSolutionCount;
        private bool _isExplanationMode;
        private bool _restorePlayerQueensOnExit;

        public Form()
        {
            InitializeComponent();
            Icon = Icon.ExtractAssociatedIcon(Application.ExecutablePath);
            _explanationTimer = new System.Windows.Forms.Timer(components)
            {
                Interval = GetExplanationInterval()
            };
            _explanationTimer.Tick += (_, _) => AdvanceExplanation();
            chessBoard.SquareClicked += HandleSquareClicked;
            resetButton.Click += (_, _) => ResetGame();
            showThreatenedCheckBox.CheckedChanged += (_, _) => UpdateBoard();
            explainSolutionButton.Click += (_, _) => EnterExplanationMode();
            solveFromMyQueensButton.Click += (_, _) => EnterExplanationFromMyQueens();
            nextStepButton.Click += (_, _) => AdvanceExplanation();
            nextSolutionButton.Click += (_, _) => ContinueToNextSolution();
            playPauseButton.Click += (_, _) => ToggleExplanationPlayback();
            exitExplanationButton.Click += (_, _) => ExitExplanationMode();
            speedTrackBar.ValueChanged += (_, _) => _explanationTimer.Interval = GetExplanationInterval();
            UpdateBoard();
        }

        private void HandleSquareClicked(int row, int column)
        {
            if (!_game.ToggleQueen(row, column))
            {
                return;
            }

            UpdateBoard();

            if (_game.IsWinningPosition)
            {
                MessageBox.Show(
                    this,
                    "Congratulations! You placed all 8 queens without conflicts.",
                    "Eight Queens",
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Information);
            }
        }

        private void ResetGame()
        {
            _game.Reset();
            UpdateBoard();
        }

        private void UpdateBoard()
        {
            queensLabel.Text = $"Queens: {_game.QueenCount} / {EightQueensGame.BoardSize}";
            chessBoard.SetGameState(_game, showThreatenedCheckBox.Checked);
        }

        private void EnterExplanationMode()
        {
            StartExplanationMode(Array.Empty<QueenPosition>(), TotalSolutionCount, false);
        }

        private void EnterExplanationFromMyQueens()
        {
            var prePlacedQueens = GetPlayerQueens();
            var conflict = FindConflictingQueens(prePlacedQueens);
            if (conflict is { } pair)
            {
                MessageBox.Show(
                    this,
                    $"The queens {pair.First.File}{pair.First.Rank} and {pair.Second.File}{pair.Second.Rank} attack each other.",
                    "Eight Queens",
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Warning);
                return;
            }

            var solutionCount = new EightQueensSolver()
                .Solve(prePlacedQueens)
                .Count(step => step.Type == EightQueensSolverStepType.Solution);
            if (solutionCount == 0)
            {
                MessageBox.Show(
                    this,
                    "No solution with these queens",
                    "Eight Queens",
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Information);
                return;
            }

            StartExplanationMode(prePlacedQueens, solutionCount, true);
        }

        private void StartExplanationMode(
            IReadOnlyCollection<QueenPosition> fixedQueens,
            int totalSolutionCount,
            bool restorePlayerQueensOnExit)
        {
            _explanationTimer.Stop();
            if (!restorePlayerQueensOnExit)
            {
                _game.Reset();
            }

            ResetExplanationSearch();
            _explanationQueens.Clear();
            _fixedExplanationQueens.Clear();
            _fixedExplanationQueens.UnionWith(fixedQueens);
            foreach (var queen in fixedQueens)
            {
                _explanationQueens[queen.Rank] = queen.File;
            }

            _totalSolutionCount = totalSolutionCount;
            _restorePlayerQueensOnExit = restorePlayerQueensOnExit;
            _solverSteps = new EightQueensSolver().Solve(fixedQueens).GetEnumerator();
            var hasSteps = LoadStepsThroughNextSolution();
            _currentExplanationStep = -1;
            _isExplanationMode = true;

            explanationPanel.Visible = true;
            resetButton.Visible = false;
            showThreatenedCheckBox.Visible = false;
            explainSolutionButton.Visible = false;
            solveFromMyQueensButton.Visible = false;
            nextStepButton.Enabled = hasSteps;
            nextSolutionButton.Enabled = false;
            playPauseButton.Enabled = hasSteps;
            playPauseButton.Text = "Play";
            stepProgressLabel.Text = $"Step 0 of {_explanationSteps.Count}";
            explanationTextLabel.Text = "Ready to explain the search. Select Next Step or Play.";
            queensLabel.Text = $"Queens: {_explanationQueens.Count} / {EightQueensGame.BoardSize}";
            chessBoard.SetExplanationState(_explanationQueens.Select(AsQueenPosition), null, null, _fixedExplanationQueens);
        }

        private void AdvanceExplanation()
        {
            if (!_isExplanationMode || _currentExplanationStep + 1 >= _explanationSteps.Count)
            {
                StopExplanationPlayback();
                return;
            }

            _currentExplanationStep++;
            var step = _explanationSteps[_currentExplanationStep];
            switch (step.Type)
            {
                case EightQueensSolverStepType.Place:
                    _explanationQueens[step.Rank] = step.File;
                    break;
                case EightQueensSolverStepType.Backtrack:
                    _explanationQueens.Remove(step.Rank);
                    break;
            }

            queensLabel.Text = $"Queens: {_explanationQueens.Count} / {EightQueensGame.BoardSize}";
            stepProgressLabel.Text = $"Step {_completedExplanationSteps + _currentExplanationStep + 1} of {_completedExplanationSteps + _explanationSteps.Count}";
            if (step.Type == EightQueensSolverStepType.Solution)
            {
                _solutionCount++;
            }

            var attackers = step.Type == EightQueensSolverStepType.Reject
                ? FindAttackers(step)
                : new List<(QueenPosition Queen, QueenRejectionReason Reason)>();
            explanationTextLabel.Text = ExplainStep(step, attackers, _solutionCount, _totalSolutionCount);
            chessBoard.SetExplanationState(
                _explanationQueens.Select(AsQueenPosition),
                step,
                attackers.Select(attacker => attacker.Queen),
                _fixedExplanationQueens);

            if (step.Type == EightQueensSolverStepType.Solution)
            {
                StopExplanationPlayback();
                nextStepButton.Enabled = false;
                playPauseButton.Enabled = false;
                nextSolutionButton.Enabled = _solutionCount < _totalSolutionCount;
            }
            else if (step.Type == EightQueensSolverStepType.NoSolution)
            {
                StopExplanationPlayback();
                nextStepButton.Enabled = false;
                playPauseButton.Enabled = false;
                nextSolutionButton.Enabled = false;
            }
        }

        private void ContinueToNextSolution()
        {
            if (!_isExplanationMode || _solutionCount >= _totalSolutionCount
                || _currentExplanationStep < 0
                || _explanationSteps[_currentExplanationStep].Type != EightQueensSolverStepType.Solution)
            {
                return;
            }

            StopExplanationPlayback();
            _completedExplanationSteps += _explanationSteps.Count;
            var hasSteps = LoadStepsThroughNextSolution();
            _currentExplanationStep = -1;
            nextSolutionButton.Enabled = false;
            nextStepButton.Enabled = hasSteps;
            playPauseButton.Enabled = hasSteps;
            stepProgressLabel.Text = $"Step {_completedExplanationSteps} of {_completedExplanationSteps + _explanationSteps.Count}";
            explanationTextLabel.Text = hasSteps
                ? $"Continuing search for solution {_solutionCount + 1}. Select Next Step or Play."
                : "No more solutions found.";
        }

        private void ToggleExplanationPlayback()
        {
            if (!_isExplanationMode || _currentExplanationStep + 1 >= _explanationSteps.Count)
            {
                return;
            }

            if (_explanationTimer.Enabled)
            {
                StopExplanationPlayback();
            }
            else
            {
                _explanationTimer.Interval = GetExplanationInterval();
                _explanationTimer.Start();
                playPauseButton.Text = "Pause";
            }
        }

        private void StopExplanationPlayback()
        {
            _explanationTimer.Stop();
            playPauseButton.Text = "Play";
        }

        private void ExitExplanationMode()
        {
            var restorePlayerQueens = _restorePlayerQueensOnExit;
            _explanationTimer.Stop();
            _isExplanationMode = false;
            ResetExplanationSearch();
            _explanationQueens.Clear();
            _fixedExplanationQueens.Clear();
            _currentExplanationStep = -1;

            explanationPanel.Visible = false;
            resetButton.Visible = true;
            showThreatenedCheckBox.Visible = true;
            explainSolutionButton.Visible = true;
            solveFromMyQueensButton.Visible = true;
            nextStepButton.Enabled = true;
            nextSolutionButton.Enabled = false;
            playPauseButton.Enabled = true;
            playPauseButton.Text = "Play";
            explanationTextLabel.Text = string.Empty;

            if (!restorePlayerQueens)
            {
                _game.Reset();
            }

            _restorePlayerQueensOnExit = false;
            UpdateBoard();
        }

        private int GetExplanationInterval()
        {
            return 2100 - speedTrackBar.Value;
        }

        private void ResetExplanationSearch()
        {
            _solverSteps?.Dispose();
            _solverSteps = null;
            _explanationSteps.Clear();
            _completedExplanationSteps = 0;
            _solutionCount = 0;
        }

        private QueenPosition[] GetPlayerQueens()
        {
            var queens = new List<QueenPosition>(_game.QueenCount);
            for (var row = 0; row < EightQueensGame.BoardSize; row++)
            {
                for (var column = 0; column < EightQueensGame.BoardSize; column++)
                {
                    if (_game.IsQueenAt(row, column))
                    {
                        queens.Add(new QueenPosition(
                            EightQueensGame.BoardSize - row,
                            (char)('a' + column)));
                    }
                }
            }

            return queens.ToArray();
        }

        private static (QueenPosition First, QueenPosition Second)? FindConflictingQueens(
            IReadOnlyList<QueenPosition> queens)
        {
            for (var firstIndex = 0; firstIndex < queens.Count; firstIndex++)
            {
                var first = queens[firstIndex];
                for (var secondIndex = firstIndex + 1; secondIndex < queens.Count; secondIndex++)
                {
                    var second = queens[secondIndex];
                    if (first.Rank == second.Rank
                        || first.File == second.File
                        || Math.Abs(first.Rank - second.Rank) == Math.Abs(first.File - second.File))
                    {
                        return (first, second);
                    }
                }
            }

            return null;
        }

        private bool LoadStepsThroughNextSolution()
        {
            _explanationSteps.Clear();
            if (_solverSteps is null)
            {
                return false;
            }

            while (_solverSteps.MoveNext())
            {
                var step = _solverSteps.Current;
                _explanationSteps.Add(step);
                if (step.Type == EightQueensSolverStepType.Solution)
                {
                    return true;
                }
            }

            _solverSteps.Dispose();
            _solverSteps = null;
            return _explanationSteps.Count > 0;
        }

        private static QueenPosition AsQueenPosition(KeyValuePair<int, char> queen)
        {
            return new QueenPosition(queen.Key, queen.Value);
        }

        private static string ExplainStep(
            EightQueensSolverStep step,
            IReadOnlyList<(QueenPosition Queen, QueenRejectionReason Reason)> attackers,
            int solutionCount,
            int totalSolutionCount)
        {
            if (step.Type is EightQueensSolverStepType.Solution or EightQueensSolverStepType.NoSolution)
            {
                return step.Type == EightQueensSolverStepType.Solution
                    ? $"Solution {solutionCount} of {totalSolutionCount} found."
                    : "No solution exists for these fixed queens.";
            }

            var square = $"{step.File}{step.Rank}";
            return step.Type switch
            {
                EightQueensSolverStepType.Try => $"Trying {square}: check whether this square conflicts with a previously placed queen.",
                EightQueensSolverStepType.Reject => ExplainRejection(square, attackers),
                EightQueensSolverStepType.Place => $"Accepted {square}: no previously placed queen attacks it, so place a queen here.",
                EightQueensSolverStepType.Backtrack => $"Backtrack from {square}: no completion was found with this choice, so remove this queen and continue searching.",
                _ => string.Empty
            };
        }

        private List<(QueenPosition Queen, QueenRejectionReason Reason)> FindAttackers(EightQueensSolverStep step)
        {
            var attackers = new List<(QueenPosition Queen, QueenRejectionReason Reason)>();
            foreach (var placedQueen in _explanationQueens.Select(AsQueenPosition))
            {
                if (placedQueen.File == step.File)
                {
                    attackers.Add((placedQueen, QueenRejectionReason.Column));
                }
                else if (Math.Abs(placedQueen.Rank - step.Rank) == Math.Abs(placedQueen.File - step.File))
                {
                    attackers.Add((placedQueen, QueenRejectionReason.Diagonal));
                }
            }

            return attackers;
        }

        private static string ExplainRejection(
            string square,
            IReadOnlyList<(QueenPosition Queen, QueenRejectionReason Reason)> attackers)
        {
            if (attackers.Count == 0)
            {
                return $"Rejected {square}: attacked by a placed queen.";
            }

            var reasons = attackers
                .GroupBy(attacker => attacker.Reason)
                .OrderByDescending(group => group.Key)
                .Select(group => $"same {group.Key switch
                {
                    QueenRejectionReason.Column => "file",
                    QueenRejectionReason.Diagonal => "diagonal",
                    _ => "line"
                }} as {string.Join(", ", group.Select(attacker => $"{attacker.Queen.File}{attacker.Queen.Rank}"))}");

            return $"Rejected {square}: {string.Join("; ", reasons)}.";
        }

        protected override void OnHandleCreated(EventArgs e)
        {
            base.OnHandleCreated(e);
            TryEnableDarkTitleBar();
        }

        private void TryEnableDarkTitleBar()
        {
            try
            {
                var enabled = 1;
                var result = DwmSetWindowAttribute(
                    Handle,
                    DwmwaUseImmersiveDarkMode,
                    ref enabled,
                    sizeof(int));

                if (result != 0)
                {
                    DwmSetWindowAttribute(
                        Handle,
                        DwmwaUseImmersiveDarkModeBefore20H1,
                        ref enabled,
                        sizeof(int));
                }
            }
            catch (DllNotFoundException)
            {
            }
            catch (EntryPointNotFoundException)
            {
            }
        }

        [DllImport("dwmapi.dll", PreserveSig = true)]
        private static extern int DwmSetWindowAttribute(
            IntPtr hwnd,
            int attribute,
            ref int attributeValue,
            int attributeSize);
    }
}
