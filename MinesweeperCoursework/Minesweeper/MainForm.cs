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
        FormBorderStyle = FormBorderStyle.Sizable;
        MaximizeBox = true;
        ClientSize = new Size(1040, 740);
        MinimumSize = new Size(760, 560);
        Font = new Font("Segoe UI", 10);
        BackColor = Color.FromArgb(245, 247, 250);
        ForeColor = Color.FromArgb(35, 43, 55);

        foreach (DifficultyOption option in DifficultyOption.All) _difficulty.Items.Add(option);
        _difficulty.SelectedIndex = 0;


        var header = new FlowLayoutPanel
        {
            Dock = DockStyle.Top,
            Height = 112,
            FlowDirection = FlowDirection.LeftToRight,
            WrapContents = true,
            AutoScroll = false,
            Padding = new Padding(18, 12, 18, 8),
            BackColor = BackColor
        };

        var title = new Label
        {
            Text = "САПЁР",
            Font = new Font("Segoe UI Semibold", 16),
            AutoSize = false,
            Width = 115,
            Height = 38,
            TextAlign = ContentAlignment.MiddleLeft,
            Margin = new Padding(0, 0, 10, 0)
        };

        header.Controls.Add(title);

        var levelLabel = new Label
        {
            Text = "Уровень",
            AutoSize = true,
            Margin = new Padding(0, 10, 7, 0)
        };

        header.Controls.Add(levelLabel);

        _difficulty.Margin = new Padding(0, 2, 8, 0);
        _difficulty.Width = 130;
        header.Controls.Add(_difficulty);

        var newGame = MakeButton("Новая игра");
        newGame.Click += (_, _) => StartGame();
        header.Controls.Add(newGame);

        var scores = MakeButton("Рекорды");
        scores.Click += (_, _) => ShowScores();
        header.Controls.Add(scores);

        var help = MakeButton("Справка");
        help.Click += (_, _) => ShowHelp();
        header.Controls.Add(help);

        var theme = MakeButton("☾ Тема");
        theme.Click += (_, _) =>
        {
            _darkTheme = !_darkTheme;
            ApplyTheme();
        };
        header.Controls.Add(theme);

        _time.Margin = new Padding(8, 10, 8, 0);
        header.Controls.Add(_time);

        _mines.Margin = new Padding(5, 10, 0, 0);
        header.Controls.Add(_mines);


        var footer = new Panel { Dock = DockStyle.Bottom, Height = 48, Padding = new Padding(20, 12, 12, 8) };
        footer.Controls.Add(_status);
        _boardHost.Padding = new Padding(12);
        _boardHost.Resize += (_, _) => FitBoardToHost();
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
        FitBoardToHost();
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

    private void ShowHelp()
    {
        using var form = new HelpForm(_darkTheme);
        form.ShowDialog(this);
    }

    private void FitBoardToHost()
    {
        if (_board is null || _boardHost.ClientSize.Width <= 0 || _boardHost.ClientSize.Height <= 0) return;

        // Подбираем размер клетки так, чтобы всё поле помещалось в доступную область.
        float availableWidth = Math.Max(1, _boardHost.ClientSize.Width - _boardHost.Padding.Horizontal);
        float availableHeight = Math.Max(1, _boardHost.ClientSize.Height - _boardHost.Padding.Vertical);
        float widthFactor = 1.5f * _game.Difficulty.Columns + 0.5f;
        float heightFactor = 1.7320508f * _game.Difficulty.Rows + 0.8660254f;
        float radius = Math.Min(19f, Math.Min((availableWidth - 12) / widthFactor, (availableHeight - 12) / heightFactor));
        _board.SetCellRadius(Math.Max(8f, radius));

        int x = Math.Max(12, (_boardHost.ClientSize.Width - _board.Width) / 2);
        int y = Math.Max(12, (_boardHost.ClientSize.Height - _board.Height) / 2);
        _board.Location = new Point(x, y);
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
