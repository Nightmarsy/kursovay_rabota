namespace Minesweeper;

public sealed class GameEngine
{
    private readonly Random _random = new();
    private bool _minesPlaced;

    public DifficultyOption Difficulty { get; private set; } = DifficultyOption.All[0];
    public Cell[,] Cells { get; private set; } = new Cell[0, 0];
    public bool IsGameOver { get; private set; }
    public bool IsWon { get; private set; }
    public int FlagsCount { get; private set; }
    public int RevealedSafeCells { get; private set; }

    public void StartNewGame(DifficultyOption difficulty)
    {
        Difficulty = difficulty;
        Cells = new Cell[difficulty.Rows, difficulty.Columns];
        for (int r = 0; r < difficulty.Rows; r++)
            for (int c = 0; c < difficulty.Columns; c++)
                Cells[r, c] = new Cell();

        _minesPlaced = false;
        IsGameOver = false;
        IsWon = false;
        FlagsCount = 0;
        RevealedSafeCells = 0;
    }

    public void ToggleFlag(int row, int col)
    {
        if (IsGameOver) return;
        Cell cell = Cells[row, col];
        if (cell.IsRevealed) return;

        if (cell.IsFlagged) { cell.IsFlagged = false; FlagsCount--; }
        else if (FlagsCount < Difficulty.Mines) { cell.IsFlagged = true; FlagsCount++; }
    }

    public void Reveal(int row, int col)
    {
        if (IsGameOver) return;
        Cell selected = Cells[row, col];
        if (selected.IsRevealed || selected.IsFlagged) return;

        if (!_minesPlaced)
        {
            PlaceMines(row, col);
            CalculateAdjacentMines();
            _minesPlaced = true;
        }

        if (selected.IsMine)
        {
            selected.IsRevealed = true;
            IsGameOver = true;
            IsWon = false;
            return;
        }

        RevealArea(row, col);
        CheckWin();
    }

    public void Chord(int row, int col)
    {
        if (IsGameOver || !Cells[row, col].IsRevealed) return;
        Cell cell = Cells[row, col];
        var neighbours = Neighbours(row, col).ToList();
        if (neighbours.Count(p => Cells[p.r, p.c].IsFlagged) != cell.AdjacentMines) return;

        foreach (var p in neighbours)
        {
            Cell next = Cells[p.r, p.c];
            if (!next.IsRevealed && !next.IsFlagged) Reveal(p.r, p.c);
            if (IsGameOver) return;
        }
    }

    public void AutoFlag(int row, int col)
    {
        if (IsGameOver || !Cells[row, col].IsRevealed) return;
        var neighbours = Neighbours(row, col).ToList();
        int flagged = neighbours.Count(p => Cells[p.r, p.c].IsFlagged);
        var closed = neighbours.Where(p => !Cells[p.r, p.c].IsRevealed && !Cells[p.r, p.c].IsFlagged).ToList();
        int missing = Cells[row, col].AdjacentMines - flagged;
        if (missing > 0 && closed.Count == missing)
            foreach (var p in closed) ToggleFlag(p.r, p.c);
    }

    private void PlaceMines(int safeRow, int safeCol)
    {
        var candidates = new List<(int r, int c)>();
        var safe = Neighbours(safeRow, safeCol).Append((safeRow, safeCol)).ToHashSet();
        for (int r = 0; r < Difficulty.Rows; r++)
            for (int c = 0; c < Difficulty.Columns; c++)
                if (!safe.Contains((r, c))) candidates.Add((r, c));

        foreach (var p in candidates.OrderBy(_ => _random.Next()).Take(Difficulty.Mines))
            Cells[p.r, p.c].IsMine = true;
    }

    private void CalculateAdjacentMines()
    {
        for (int r = 0; r < Difficulty.Rows; r++)
            for (int c = 0; c < Difficulty.Columns; c++)
                Cells[r, c].AdjacentMines = Neighbours(r, c).Count(p => Cells[p.r, p.c].IsMine);
    }

    private void RevealArea(int startRow, int startCol)
    {
        var queue = new Queue<(int r, int c)>();
        queue.Enqueue((startRow, startCol));
        while (queue.Count > 0)
        {
            var (r, c) = queue.Dequeue();
            Cell cell = Cells[r, c];
            if (cell.IsRevealed || cell.IsFlagged || cell.IsMine) continue;
            cell.IsRevealed = true;
            RevealedSafeCells++;
            if (cell.AdjacentMines == 0)
                foreach (var p in Neighbours(r, c))
                    if (!Cells[p.r, p.c].IsRevealed && !Cells[p.r, p.c].IsFlagged && !Cells[p.r, p.c].IsMine)
                        queue.Enqueue(p);
        }
    }

    private IEnumerable<(int r, int c)> Neighbours(int row, int col)
    {
        // Вертикальные столбцы шестиугольников смещены через один.
        int[,] offsets = col % 2 == 0
            ? new[,] { { -1, 0 }, { 1, 0 }, { -1, -1 }, { 0, -1 }, { -1, 1 }, { 0, 1 } }
            : new[,] { { -1, 0 }, { 1, 0 }, { 0, -1 }, { 1, -1 }, { 0, 1 }, { 1, 1 } };

        for (int i = 0; i < 6; i++)
        {
            int r = row + offsets[i, 0];
            int c = col + offsets[i, 1];
            if (r >= 0 && r < Difficulty.Rows && c >= 0 && c < Difficulty.Columns)
                yield return (r, c);
        }
    }

    private void CheckWin()
    {
        if (RevealedSafeCells == Difficulty.Rows * Difficulty.Columns - Difficulty.Mines)
        {
            IsGameOver = true;
            IsWon = true;
        }
    }
}
