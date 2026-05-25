using System;

namespace EpicMinesweeper
{
    public class MinesweeperEngine
    {
        public int Rows { get; private set; }
        public int Cols { get; private set; }
        public int TotalMines { get; private set; }
        public int MinesLeft { get; set; }
        public bool IsFirstClick { get; set; } = true;
        public bool GameOver { get; set; } = false;

        public int[,] GridData { get; private set; }
        public bool[,] IsRevealed { get; private set; }
        public bool[,] IsFlagged { get; private set; }

        public int CellsOpened { get; set; } = 0;
        public int FlagsPlaced { get; set; } = 0;

        public MinesweeperEngine(int rows, int cols, double minePercent)
        {
            Rows = rows;
            Cols = cols;
            TotalMines = (int)(rows * cols * minePercent);
            MinesLeft = TotalMines;

            GridData = new int[rows, cols];
            IsRevealed = new bool[rows, cols];
            IsFlagged = new bool[rows, cols];
        }

        public void PlaceMines(int firstR, int firstC)
        {
            var rand = new Random();
            int placed = 0;

            while (placed < TotalMines)
            {
                int r = rand.Next(Rows);
                int c = rand.Next(Cols);

                if (GridData[r, c] != -1 && (Math.Abs(r - firstR) > 1 || Math.Abs(c - firstC) > 1))
                {
                    GridData[r, c] = -1;
                    placed++;
                }
            }
            CalculateNumbers();
        }

        private void CalculateNumbers()
        {
            for (int r = 0; r < Rows; r++)
            {
                for (int c = 0; c < Cols; c++)
                {
                    if (GridData[r, c] == -1) continue;
                    int cnt = 0;
                    for (int dr = -1; dr <= 1; dr++)
                    {
                        for (int dc = -1; dc <= 1; dc++)
                        {
                            int nr = r + dr, nc = c + dc;
                            if (nr >= 0 && nr < Rows && nc >= 0 && nc < Cols && GridData[nr, nc] == -1)
                                cnt++;
                        }
                    }
                    GridData[r, c] = cnt;
                }
            }
        }

        public bool CheckWin()
        {
            for (int r = 0; r < Rows; r++)
            {
                for (int c = 0; c < Cols; c++)
                {
                    if (GridData[r, c] != -1 && !IsRevealed[r, c])
                        return false;
                }
            }
            return true;
        }
    }
}