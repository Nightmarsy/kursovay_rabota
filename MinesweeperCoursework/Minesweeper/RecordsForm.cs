namespace Minesweeper;

public sealed class RecordsForm : Form
{
    public RecordsForm(IReadOnlyList<ScoreEntry> scores, bool darkTheme)
    {
        Text = "Рекорды";
        StartPosition = FormStartPosition.CenterParent;
        FormBorderStyle = FormBorderStyle.FixedDialog;
        MaximizeBox = false;
        MinimizeBox = false;
        ClientSize = new Size(560, 390);
        Font = new Font("Segoe UI", 10);
        BackColor = darkTheme ? Color.FromArgb(27, 33, 43) : Color.White;
        ForeColor = darkTheme ? Color.WhiteSmoke : Color.FromArgb(35, 43, 55);

        var heading = new Label { Text = "Лучшие результаты", Font = new Font("Segoe UI Semibold", 17), AutoSize = true, Location = new Point(22, 18) };
        Controls.Add(heading);
        var grid = new DataGridView
        {
            Location = new Point(22, 65), Size = new Size(516, 260),
            ReadOnly = true, AllowUserToAddRows = false, AllowUserToDeleteRows = false,
            AllowUserToResizeRows = false, RowHeadersVisible = false,
            AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill,
            BackgroundColor = darkTheme ? Color.FromArgb(35, 43, 55) : Color.FromArgb(248, 250, 252),
            BorderStyle = BorderStyle.None, SelectionMode = DataGridViewSelectionMode.FullRowSelect
        };
        grid.Columns.Add("difficulty", "Сложность");
        grid.Columns.Add("time", "Время");
        grid.Columns.Add("date", "Дата");
        foreach (ScoreEntry score in scores.OrderBy(s => s.Seconds))
            grid.Rows.Add(score.Difficulty, score.FormattedTime, score.AchievedAt.ToString("dd.MM.yyyy HH:mm"));
        if (scores.Count == 0) grid.Rows.Add("Пока нет рекордов", "—", "—");
        Controls.Add(grid);

        var close = new Button { Text = "Закрыть", DialogResult = DialogResult.OK, Location = new Point(438, 340), Size = new Size(100, 32), FlatStyle = FlatStyle.Flat };
        Controls.Add(close);
        AcceptButton = close;
    }
}
