namespace Minesweeper;

public sealed class HelpForm : Form
{
    public HelpForm(bool darkTheme)
    {
        Text = "Справка — Сапёр";
        StartPosition = FormStartPosition.CenterParent;
        FormBorderStyle = FormBorderStyle.FixedDialog;
        MaximizeBox = false;
        MinimizeBox = false;
        ShowInTaskbar = false;
        ClientSize = new Size(650, 560);
        MinimumSize = MaximumSize = Size;
        Font = new Font("Segoe UI", 10);

        Color background = darkTheme ? Color.FromArgb(21, 25, 33) : Color.FromArgb(248, 250, 253);
        Color foreground = darkTheme ? Color.FromArgb(235, 239, 245) : Color.FromArgb(35, 43, 55);
        BackColor = background;
        ForeColor = foreground;

        var heading = new Label
        {
            Text = "Как играть в Сапёра",
            Font = new Font("Segoe UI Semibold", 19, FontStyle.Bold),
            AutoSize = true,
            Location = new Point(24, 20),
            ForeColor = foreground
        };

        var content = new RichTextBox
        {
            ReadOnly = true,
            BorderStyle = BorderStyle.None,
            DetectUrls = false,
            BackColor = background,
            ForeColor = foreground,
            Font = new Font("Segoe UI", 10.5f),
            Location = new Point(26, 72),
            Size = new Size(598, 410),
            ScrollBars = RichTextBoxScrollBars.Vertical,
            Text =
                "ЧТО ЭТО ЗА ИГРА\n" +
                "Сапёр — логическая игра, в которой нужно открыть все безопасные клетки, не подорвавшись на минах. " +
                "В этой версии игровое поле состоит из шестиугольных клеток. У каждой клетки до шести соседей.\n\n" +
                "КАК ИГРАТЬ\n" +
                "• Щёлкните левой кнопкой мыши по закрытой клетке, чтобы открыть её.\n" +
                "• Число в открытой клетке показывает, сколько мин находится среди её соседей.\n" +
                "• Щёлкните правой кнопкой по закрытой клетке, чтобы поставить или снять флажок. Используйте флажки, чтобы отметить предполагаемые мины.\n" +
                "• Если открыть клетку без соседних мин, игра автоматически откроет соседние безопасные клетки и продолжит раскрытие пустой области.\n\n" +
                "ДОПОЛНИТЕЛЬНЫЕ ДЕЙСТВИЯ\n" +
                "• Левая кнопка по уже открытой клетке с числом проверяет соседей. Если количество флажков вокруг совпадает с числом, остальные соседние закрытые клетки будут открыты.\n" +
                "• Shift + левая кнопка по открытой клетке с числом автоматически поставит флажки, если число закрытых соседей равно количеству мин, которые ещё нужно отметить.\n\n" +
                "ПОБЕДА И ПОРАЖЕНИЕ\n" +
                "Победа наступает, когда открыты все клетки без мин. Если открыть клетку с миной, игра заканчивается. Время партии и количество оставшихся мин отображаются над полем.\n\n" +
                "НАСТРОЙКИ\n" +
                "Выберите сложность в верхней панели. Кнопка «Новая игра» начинает партию заново, «Рекорды» открывает таблицу лучших результатов, а кнопка темы переключает светлое и тёмное оформление. Размер шестиугольников автоматически подстраивается под размер окна."
        };

        var close = new Button
        {
            Text = "Понятно",
            DialogResult = DialogResult.OK,
            FlatStyle = FlatStyle.Flat,
            Size = new Size(112, 36),
            Location = new Point(512, 504),
            BackColor = darkTheme ? Color.FromArgb(49, 59, 74) : Color.FromArgb(231, 237, 245),
            ForeColor = foreground
        };

        Controls.Add(heading);
        Controls.Add(content);
        Controls.Add(close);
        AcceptButton = close;
    }
}
