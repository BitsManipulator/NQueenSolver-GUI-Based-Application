using System;
using System.Collections.Generic;
using System.Text;

namespace NQueenSolver
{
    internal class Solver
    {
        public int[,] Board { get; private set; }
        private int size;
        private int currentRow;
        private int[] positions;
        private bool finished;

        public Solver(int n)
        {
            size = n;
            Board = new int[n, n];
            currentRow = 0;
            positions = new int[n];
            for (int i = 0; i < n; i++) positions[i] = -1;
            finished = false;
        }

        private bool IsSafe(int row, int col)
        {
            for (int i = 0; i < row; i++)
            {
                int c = positions[i];
                if (c == col || Math.Abs(row - i) == Math.Abs(col - c))
                    return false;
            }
            return true;
        }

        public bool Next()
        {
            if (finished) return false;

            while (currentRow >= 0 && currentRow < size)
            {
                int startCol = positions[currentRow] + 1;
                bool placed = false;

                for (int col = startCol; col < size; col++)
                {
                    if (IsSafe(currentRow, col))
                    {
                        Board[currentRow, col] = 1;
                        positions[currentRow] = col;
                        currentRow++;
                        placed = true;
                        return true;
                    }
                }

                if (!placed)
                {
                    positions[currentRow] = -1;
                    currentRow--;
                    if (currentRow < 0)
                    {
                        finished = true;
                        return false;
                    }
                    int lastCol = positions[currentRow];
                    Board[currentRow, lastCol] = 0;
                }
            }

            finished = true;
            return false;
        }

        public bool IsFinished => finished;
        public bool HasSolution => finished && currentRow == size;
    }
}
