namespace EightQueens
{
    public sealed class ThemeButton : Button
    {
        protected override void OnPaint(PaintEventArgs e)
        {
            if (Enabled)
            {
                base.OnPaint(e);
                return;
            }

            var bounds = ClientRectangle;
            using var backgroundBrush = new SolidBrush(Color.FromArgb(38, 38, 38));
            using var borderPen = new Pen(Color.FromArgb(75, 75, 75));
            e.Graphics.FillRectangle(backgroundBrush, bounds);
            e.Graphics.DrawRectangle(borderPen, 0, 0, bounds.Width - 1, bounds.Height - 1);
            TextRenderer.DrawText(
                e.Graphics,
                Text,
                Font,
                bounds,
                Color.FromArgb(190, 190, 190),
                TextFormatFlags.HorizontalCenter
                    | TextFormatFlags.VerticalCenter
                    | TextFormatFlags.EndEllipsis
                    | TextFormatFlags.NoPrefix);
        }
    }
}
