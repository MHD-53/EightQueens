using System.Runtime.InteropServices;

namespace EightQueens
{
    public partial class Form : System.Windows.Forms.Form
    {
        private const int DwmwaUseImmersiveDarkMode = 20;
        private const int DwmwaUseImmersiveDarkModeBefore20H1 = 19;
        private readonly EightQueensGame _game = new();
        private readonly Dictionary<int, char> _explanationQueens = new();
        private List<EightQueensSolverStep> _explanationSteps = new();
        private System.Windows.Forms.Timer _explanationTimer = null!;
        private int _currentExplanationStep = -1;
        private bool _isExplanationMode;

        public Form()
        {
            InitializeComponent();
            _explanationTimer = new System.Windows.Forms.Timer(components)
            {
                Interval = GetExplanationInterval()
            };
            _explanationTimer.Tick += (_, _) => AdvanceExplanation();
            explanationPanel.SizeChanged += (_, _) => UpdateExplanationPanelHeight();
            chessBoard.SquareClicked += HandleSquareClicked;
            resetButton.Click += (_, _) => ResetGame();
            showThreatenedCheckBox.CheckedChanged += (_, _) => UpdateBoard();
            explainSolutionButton.Click += (_, _) => EnterExplanationMode();
            nextStepButton.Click += (_, _) => AdvanceExplanation();
            playPauseButton.Click += (_, _) => ToggleExplanationPlayback();
            exitExplanationButton.Click += (_, _) => ExitExplanationMode();
            speedTrackBar.ValueChanged += (_, _) => _explanationTimer.Interval = GetExplanationInterval();
            UpdateExplanationPanelHeight();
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
            _explanationTimer.Stop();
            _game.Reset();
            _explanationQueens.Clear();
            _explanationSteps = TakeThroughFirstSolution(new EightQueensSolver().Solve()).ToList();
            _currentExplanationStep = -1;
            _isExplanationMode = true;

            explanationPanel.Visible = true;
            resetButton.Visible = false;
            showThreatenedCheckBox.Visible = false;
            explainSolutionButton.Visible = false;
            nextStepButton.Enabled = _explanationSteps.Count > 0;
            playPauseButton.Enabled = _explanationSteps.Count > 0;
            playPauseButton.Text = "Play";
            stepProgressLabel.Text = $"Step 0 of {_explanationSteps.Count}";
            explanationTextLabel.Text = "Ready to explain the search. Select Next Step or Play.";
            queensLabel.Text = $"Queens: 0 / {EightQueensGame.BoardSize}";
            chessBoard.SetExplanationState(_explanationQueens.Select(AsQueenPosition), null);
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
            stepProgressLabel.Text = $"Step {_currentExplanationStep + 1} of {_explanationSteps.Count}";
            explanationTextLabel.Text = ExplainStep(step);
            chessBoard.SetExplanationState(_explanationQueens.Select(AsQueenPosition), step);

            if (_currentExplanationStep + 1 == _explanationSteps.Count)
            {
                StopExplanationPlayback();
                nextStepButton.Enabled = false;
                playPauseButton.Enabled = false;
            }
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
            _explanationTimer.Stop();
            _isExplanationMode = false;
            _explanationSteps.Clear();
            _explanationQueens.Clear();
            _currentExplanationStep = -1;

            explanationPanel.Visible = false;
            resetButton.Visible = true;
            showThreatenedCheckBox.Visible = true;
            explainSolutionButton.Visible = true;
            nextStepButton.Enabled = true;
            playPauseButton.Enabled = true;
            playPauseButton.Text = "Play";
            explanationTextLabel.Text = string.Empty;

            _game.Reset();
            UpdateBoard();
        }

        private int GetExplanationInterval()
        {
            return 2100 - speedTrackBar.Value;
        }

        private void UpdateExplanationPanelHeight()
        {
            var controlsRow = explanationPanel.GetControlFromPosition(0, 1);
            if (controlsRow is null)
            {
                return;
            }

            var availableWidth = Math.Max(1, explanationPanel.ClientSize.Width
                - explanationPanel.Padding.Horizontal
                - controlsRow.Margin.Horizontal);
            var controlsHeight = controlsRow.GetPreferredSize(new Size(availableWidth, 0)).Height;
            var textHeight = (int)explanationPanel.RowStyles[0].Height;
            var panelHeight = textHeight + controlsHeight
                + explanationPanel.Padding.Vertical
                + controlsRow.Margin.Vertical;

            if (explanationPanel.Height != panelHeight)
            {
                explanationPanel.Height = panelHeight;
            }
        }

        private static IEnumerable<EightQueensSolverStep> TakeThroughFirstSolution(
            IEnumerable<EightQueensSolverStep> steps)
        {
            foreach (var step in steps)
            {
                yield return step;
                if (step.Type == EightQueensSolverStepType.Solution)
                {
                    yield break;
                }
            }
        }

        private static QueenPosition AsQueenPosition(KeyValuePair<int, char> queen)
        {
            return new QueenPosition(queen.Key, queen.Value);
        }

        private static string ExplainStep(EightQueensSolverStep step)
        {
            if (step.Type is EightQueensSolverStepType.Solution or EightQueensSolverStepType.NoSolution)
            {
                return step.Type == EightQueensSolverStepType.Solution
                    ? "Solution found: all eight queens are placed without conflicts."
                    : "No solution exists for these fixed queens.";
            }

            var square = $"{step.File}{step.Rank}";
            return step.Type switch
            {
                EightQueensSolverStepType.Try => $"Trying {square}: check whether this square conflicts with a previously placed queen.",
                EightQueensSolverStepType.Reject => ExplainRejection(step, square),
                EightQueensSolverStepType.Place => $"Accepted {square}: no previously placed queen attacks it, so place a queen here.",
                EightQueensSolverStepType.Backtrack => $"Backtrack from {square}: no completion was found with this choice, so remove this queen and continue searching.",
                _ => string.Empty
            };
        }

        private static string ExplainRejection(EightQueensSolverStep step, string square)
        {
            var reason = step.RejectionReason switch
            {
                QueenRejectionReason.Column => "it shares a file",
                QueenRejectionReason.Diagonal => "it lies on the same diagonal",
                _ => "it is attacked"
            };

            return step.CausedBy is QueenPosition cause
                ? $"Rejected {square}: {reason} as the queen on {cause.File}{cause.Rank}."
                : $"Rejected {square}: {reason} as another queen.";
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
