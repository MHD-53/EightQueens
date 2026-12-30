using System.Runtime.InteropServices;

namespace EightQueens
{
    public partial class Form : System.Windows.Forms.Form
    {
        private const int DwmwaUseImmersiveDarkMode = 20;
        private const int DwmwaUseImmersiveDarkModeBefore20H1 = 19;
        private readonly EightQueensGame _game = new();

        public Form()
        {
            InitializeComponent();
            chessBoard.SquareClicked += HandleSquareClicked;
            resetButton.Click += (_, _) => ResetGame();
            showThreatenedCheckBox.CheckedChanged += (_, _) => UpdateBoard();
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
