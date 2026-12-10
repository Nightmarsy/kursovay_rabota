using System.Drawing.Drawing2D;

namespace Minesweeper;

public sealed class HexBoard : Control
{
    private float _radius = 19f;
    private float Radius => _radius;
    private readonly GameEngine _game;
    private bool _darkTheme;
    private readonly System.Windows.Forms.Timer _animationTimer = new() { Interval = 35 };
    private readonly List<ConfettiParticle> _confetti = new();
    private int _animationFrame;
    private bool _endAnimation;
    private bool _wonAnimation;

    private sealed class ConfettiParticle
    {
        public float X, Y, SpeedX, SpeedY, Size;
        public Color Color;
    }

    public event Action<int, int, MouseEventArgs>? CellAction;

    public HexBoard(GameEngine game)
    {
        _game = game;
        DoubleBuffered = true;
        ResizeRedraw = true;
        BackColor = Color.FromArgb(245, 247, 250);
        SetStyle(ControlStyles.UserPaint | ControlStyles.AllPaintingInWmPaint | ControlStyles.OptimizedDoubleBuffer, true);
        _animationTimer.Tick += (_, _) =>
        {
            _animationFrame++;
            foreach (ConfettiParticle particle in _confetti)
            {
                particle.X += particle.SpeedX;
                particle.Y += particle.SpeedY;
                particle.SpeedY += 0.12f;
            }
            if (_animationFrame >= 100) _animationTimer.Stop();
            Invalidate();
        };
        UpdateBoardSize();
    }

    public void SetTheme(bool dark)
    {
        _darkTheme = dark;
        BackColor = dark ? Color.FromArgb(21, 25, 33) : Color.FromArgb(245, 247, 250);
        Invalidate();
    }

    public void SetCellRadius(float radius)
    {
        _radius = Math.Clamp(radius, 8f, 19f);
        UpdateBoardSize();
    }

    public void UpdateBoardSize()
    {
        int rows = _game.Difficulty.Rows;
        int cols = _game.Difficulty.Columns;
        int width = (int)Math.Ceiling((cols - 1) * Radius * 1.5f + Radius * 2 + 12);
        int height = (int)Math.Ceiling(rows * Radius * 1.732f + Radius * 1.732f / 2 + 12);
        Size = new Size(width, height);
        Invalidate();
    }

    public void PlayEndAnimation(bool won)
    {
        _wonAnimation = won;
        _endAnimation = true;
        _animationFrame = 0;
        _confetti.Clear();
        if (won)
        {
            var random = new Random();
            Color[] colors = { Color.FromArgb(255, 190, 70), Color.FromArgb(70, 190, 150), Color.FromArgb(100, 160, 255), Color.FromArgb(220, 110, 180), Color.FromArgb(160, 130, 240) };
            for (int i = 0; i < 75; i++)
                _confetti.Add(new ConfettiParticle
                {
                    X = random.Next(Math.Max(1, Width)), Y = random.Next(-Height, 0),
                    SpeedX = (float)(random.NextDouble() * 3 - 1.5), SpeedY = (float)(random.NextDouble() * 2 + 1),
                    Size = random.Next(4, 9), Color = colors[random.Next(colors.Length)]
                });
        }
        _animationTimer.Start();
        Invalidate();
    }

    protected override void OnPaint(PaintEventArgs e)
    {
        base.OnPaint(e);
        e.Graphics.SmoothingMode = SmoothingMode.AntiAlias;
        e.Graphics.Clear(BackColor);

        for (int r = 0; r < _game.Difficulty.Rows; r++)
        for (int c = 0; c < _game.Difficulty.Columns; c++)
        {
            Cell cell = _game.Cells[r, c];
            PointF center = CenterOf(r, c);
            PointF[] polygon = Hexagon(center);
            Color fill = cell.IsRevealed
                ? (_darkTheme ? Color.FromArgb(55, 63, 76) : Color.FromArgb(229, 234, 241))
                : (_darkTheme ? Color.FromArgb(49, 59, 74) : Color.White);
            if (cell.IsFlagged) fill = _darkTheme ? Color.FromArgb(91, 75, 43) : Color.FromArgb(255, 244, 214);
            if (_game.IsGameOver && cell.IsMine && !cell.IsFlagged)
                fill = _darkTheme ? Color.FromArgb(105, 48, 55) : Color.FromArgb(255, 225, 225);

            using var brush = new SolidBrush(fill);
            using var pen = new Pen(_darkTheme ? Color.FromArgb(87, 101, 122) : Color.FromArgb(211, 219, 229), 1.2f);
            e.Graphics.FillPolygon(brush, polygon);
            e.Graphics.DrawPolygon(pen, polygon);

            string text = cell.IsFlagged ? "⚑" : cell.IsRevealed
                ? (cell.IsMine ? "✹" : cell.AdjacentMines == 0 ? "" : cell.AdjacentMines.ToString())
                : _game.IsGameOver && cell.IsMine ? "✹" : "";
            if (text.Length > 0)
            {
                Color color = cell.IsFlagged ? Color.DarkOrange : cell.IsMine ? Color.Crimson : NumberColor(cell.AdjacentMines);
                using var font = new Font("Segoe UI", 10, FontStyle.Bold);
                using var textBrush = new SolidBrush(color);
                SizeF size = e.Graphics.MeasureString(text, font);
                e.Graphics.DrawString(text, font, textBrush, center.X - size.Width / 2, center.Y - size.Height / 2);
            }
        }

        if (_endAnimation)
        {
            if (_wonAnimation)
            {
                foreach (ConfettiParticle particle in _confetti)
                {
                    using var confettiBrush = new SolidBrush(particle.Color);
                    e.Graphics.FillEllipse(confettiBrush, particle.X, particle.Y, particle.Size, particle.Size * 0.7f);
                }
            }

            float pulse = (float)(0.5 + 0.5 * Math.Sin(_animationFrame * 0.22));
            Color bannerColor = _wonAnimation
                ? Color.FromArgb(225, 28, 145, 105)
                : Color.FromArgb(225, 190, 65, 72);
            using var bannerBrush = new SolidBrush(bannerColor);
            int bannerWidth = Math.Min(420, Math.Max(250, Width - 40));
            var banner = new Rectangle((Width - bannerWidth) / 2, 18, bannerWidth, 54);
            using (var bannerPath = RoundedRectangle(banner, 12))
                e.Graphics.FillPath(bannerBrush, bannerPath);
            string message = _wonAnimation ? "ПОБЕДА! ВСЕ МИНЫ НАЙДЕНЫ" : "БУМ! ВЫ НАСТУПИЛИ НА МИНУ";
            using var bannerFont = new Font("Segoe UI Semibold", 13, FontStyle.Bold);
            using var bannerTextBrush = new SolidBrush(Color.White);
            var textSize = e.Graphics.MeasureString(message, bannerFont);
            e.Graphics.DrawString(message, bannerFont, bannerTextBrush,
                banner.X + (banner.Width - textSize.Width) / 2, banner.Y + (banner.Height - textSize.Height) / 2);

            if (!_wonAnimation)
            {
                using var pulsePen = new Pen(Color.FromArgb((int)(70 + pulse * 150), 220, 65, 75), 5);
                e.Graphics.DrawRectangle(pulsePen, 3, 3, Width - 7, Height - 7);
            }
        }
    }

    protected override void OnMouseUp(MouseEventArgs e)
    {
        base.OnMouseUp(e);
        if (TryGetCell(e.Location, out int row, out int col))
            CellAction?.Invoke(row, col, e);
    }

    private PointF CenterOf(int row, int col) => new(
        6 + Radius + col * Radius * 1.5f,
        6 + Radius * 0.8660254f + row * Radius * 1.7320508f + (col % 2) * Radius * 0.8660254f);

    private PointF[] Hexagon(PointF center)
    {
        var points = new PointF[6];
        for (int i = 0; i < 6; i++)
        {
            double angle = Math.PI / 3 * i;
            points[i] = new PointF(center.X + Radius * (float)Math.Cos(angle), center.Y + Radius * (float)Math.Sin(angle));
        }
        return points;
    }

    private bool TryGetCell(Point point, out int row, out int col)
    {
        // Проверяем ближайшие центры; число клеток невелико, поэтому алгоритм прост и надёжен.
        for (int c = 0; c < _game.Difficulty.Columns; c++)
        for (int r = 0; r < _game.Difficulty.Rows; r++)
        {
            PointF center = CenterOf(r, c);
            float dx = Math.Abs(point.X - center.X);
            float dy = Math.Abs(point.Y - center.Y);
            if (dx <= Radius && dy <= Radius * 0.8661f && dx / Radius + dy / (Radius * 0.8661f) <= 1.5f)
            { row = r; col = c; return true; }
        }
        row = col = -1;
        return false;
    }

    private static GraphicsPath RoundedRectangle(Rectangle bounds, int radius)
    {
        int diameter = radius * 2;
        var path = new GraphicsPath();
        path.AddArc(bounds.X, bounds.Y, diameter, diameter, 180, 90);
        path.AddArc(bounds.Right - diameter, bounds.Y, diameter, diameter, 270, 90);
        path.AddArc(bounds.Right - diameter, bounds.Bottom - diameter, diameter, diameter, 0, 90);
        path.AddArc(bounds.X, bounds.Bottom - diameter, diameter, diameter, 90, 90);
        path.CloseFigure();
        return path;
    }

    protected override void Dispose(bool disposing)
    {
        if (disposing) _animationTimer.Dispose();
        base.Dispose(disposing);
    }

    private static Color NumberColor(int n) => n switch
    {
        1 => Color.DodgerBlue, 2 => Color.SeaGreen, 3 => Color.IndianRed,
        4 => Color.MediumSlateBlue, 5 => Color.DarkOrange, 6 => Color.Teal,
        _ => Color.Gray
    };
}
