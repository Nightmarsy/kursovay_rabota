namespace Minesweeper;

public sealed class MainForm : Form
{
    private readonly GameEngine _game = new();
    private readonly ScoreManager _scores = new();
    private readonly System.Windows.Forms.Timer _timer = new() { Interval = 1000 };
    private readonly ComboBox _difficulty = new() { DropDownStyle = ComboBoxStyle.DropDownList, Width = 130 };
    private readonly Label _time = new() { AutoSize = true, Text = "◷ 00:00" };
    private readonly Label _mines = new() { AutoSize = true };
    private readonly Label _status = new() { AutoSize = true, Text = "Откройте безопасные клетки" };
    private readonly Panel _boardHost = new() { Dock = DockStyle.Fill, AutoScroll = true };
    private HexBoard _board = null!;
    private int _seconds;
    private bool _darkTheme;

    public MainForm()
    {
        Text = "Сапёр";
        StartPosition = FormStartPosition.CenterScreen;
        FormBorderStyle = FormBorderStyle.FixedSingle;
        MaximizeBox = false;
        ClientSize = new Size(1040, 740);
        MinimumSize = MaximumSize = Size;
        Font = new Font("Segoe UI", 10);
        BackColor = Color.FromArgb(245, 247, 250);
        ForeColor = Color.FromArgb(35, 43, 55);

        foreach (DifficultyOption option in DifficultyOption.All) _difficulty.Items.Add(option);
        _difficulty.SelectedIndex = 0;

        var header = new Panel { Dock = DockStyle.Top, Height = 76, Padding = new Padding(18, 12, 18, 8) };
        var title = new Label { Text = "САПЁР", Font = new Font("Segoe UI Semibold", 16), AutoSize = true, Location = new Point(18, 21) };
        header.Controls.Add(title);

        var toolbar = new FlowLayoutPanel { Dock = DockStyle.Right, Width = 790, FlowDirection = FlowDirection.LeftToRight, WrapContents = false, Padding = new Padding(0, 10, 0, 0) };
        toolbar.Controls.Add(new Label { Text = "Уровень", AutoSize = true, Margin = new Padding(0, 9, 7, 0) });
        toolbar.Controls.Add(_difficulty);
        var newGame = MakeButton("Новая игра"); newGame.Click += (_, _) => StartGame(); toolbar.Controls.Add(newGame);
        var scores = MakeButton("Рекорды"); scores.Click += (_, _) => ShowScores(); toolbar.Controls.Add(scores);
        var theme = MakeButton("☾ Тема"); theme.Click += (_, _) => { _darkTheme = !_darkTheme; ApplyTheme(); }; toolbar.Controls.Add(theme);
        toolbar.Controls.Add(_time);
        toolbar.Controls.Add(_mines);
        header.Controls.Add(toolbar);

        var footer = new Panel { Dock = DockStyle.Bottom, Height = 48, Padding = new Padding(20, 12, 12, 8) };
        footer.Controls.Add(_status);
        _boardHost.Padding = new Padding(12);
        Controls.Add(_boardHost);
        Controls.Add(footer);
        Controls.Add(header);

        _difficulty.SelectedIndexChanged += (_, _) => StartGame();
        _timer.Tick += (_, _) => { _seconds++; UpdateCounters(); };
        StartGame();
    }

    private static Button MakeButton(string text) => new()
    {
        Text = text, AutoSize = true, FlatStyle = FlatStyle.Flat,
        BackColor = Color.White, ForeColor = Color.FromArgb(45, 55, 70),
        Margin = new Padding(5, 0, 5, 0), Padding = new Padding(9, 5, 9, 5),
        Cursor = Cursors.Hand
    };

    private void StartGame()
    {
        _timer.Stop();
        _seconds = 0;
        _game.StartNewGame((DifficultyOption)_difficulty.SelectedItem!);
        _status.Text = "Откройте безопасные клетки · Shift + клик по числу — автофлажки";
        _boardHost.Controls.Clear();
        _board = new HexBoard(_game) { Location = new Point(12, 12) };
        _board.CellAction += HandleCellAction;
        _boardHost.Controls.Add(_board);
        ApplyTheme();
        UpdateCounters();
    }

    private void HandleCellAction(int row, int col, MouseEventArgs e)
    {
        if (_game.IsGameOver) return;
        Cell cell = _game.Cells[row, col];
        if (e.Button == MouseButtons.Right)
            _game.ToggleFlag(row, col);
        else if (e.Button == MouseButtons.Left)
        {
            if (cell.IsRevealed && (ModifierKeys & Keys.Shift) == Keys.Shift)
                _game.AutoFlag(row, col);
            else if (cell.IsRevealed)
                _game.Chord(row, col);
            else
            {
                _game.Reveal(row, col);
                if (!_timer.Enabled && !_game.IsGameOver) _timer.Start();
            }
        }
        _board.Invalidate();
        UpdateCounters();
        CheckEnd();
    }

    private void UpdateCounters()
    {
        _time.Text = $"◷  {_seconds / 60:00}:{_seconds % 60:00}";
        _mines.Text = $"✹  {_game.Difficulty.Mines - _game.FlagsCount}";
    }

    private void CheckEnd()
    {
        if (!_game.IsGameOver) return;
        _timer.Stop();
        if (_game.IsWon)
        {
            bool record = _scores.TryRegisterScore(_game.Difficulty.Name, _seconds);
            _status.Text = record ? "Победа · новый рекорд!" : "Победа! Все безопасные клетки открыты.";
            _board.PlayEndAnimation(true);
        }
        else
        {
            _status.Text = "Игра окончена · вы нашли мину";
            _board.PlayEndAnimation(false);
        }
        UpdateCounters();
    }

    private void ShowScores()
    {
        using var form = new RecordsForm(_scores.GetScores(), _darkTheme);
        form.ShowDialog(this);
    }

    private void ApplyTheme()
    {
        Color background = _darkTheme ? Color.FromArgb(21, 25, 33) : Color.FromArgb(245, 247, 250);
        Color foreground = _darkTheme ? Color.FromArgb(235, 239, 245) : Color.FromArgb(35, 43, 55);
        BackColor = background;
        ForeColor = foreground;
        foreach (Control control in Controls)
        {
            control.BackColor = background;
            control.ForeColor = foreground;
        }
        _boardHost.BackColor = background;
        _board?.SetTheme(_darkTheme);
    }

    protected override void OnFormClosed(FormClosedEventArgs e)
    {
        _timer.Stop();
        _timer.Dispose();
        base.OnFormClosed(e);
    }
}
