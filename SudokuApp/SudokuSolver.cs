using System;

namespace SudokuApp
{
    public static class SudokuSolver
    {
        private static readonly Random _random = new Random();


        // Solve the board using backtracking.
        // Returns true if a solution is found, and modifies the board in-place.
        public static bool Solve(int[,] board)
        {
            // Find the next empty cell (marked as 0)
            if (!FindEmptyCell(board, out int row, out int col))
            {
                // No empty cells left – puzzle solved
                return true;
            }

            // Try digits 1–9 in this cell
            for (int num = 1; num <= 9; num++)
            {
                if (IsValid(board, row, col, num))
                {
                    board[row, col] = num; // Tentatively place number

                    // Recursively try to solve the rest
                    if (Solve(board))
                    {
                        return true; // If deeper call returns true, propagate success
                    }

                    // Backtrack: undo the move
                    board[row, col] = 0;
                }
            }

            // If no number 1–9 works here, this path fails
            return false;
        }

        // Check if placing 'num' at (row, col) is valid under Sudoku rules
        public static bool IsValid(int[,] board, int row, int col, int num)
        {
            // Row check
            for (int c = 0; c < 9; c++)
            {
                if (board[row, c] == num)
                    return false;
            }

            // Column check
            for (int r = 0; r < 9; r++)
            {
                if (board[r, col] == num)
                    return false;
            }

            // 3×3 box check
            int startRow = row / 3 * 3;
            int startCol = col / 3 * 3;

            for (int r = 0; r < 3; r++)
            {
                for (int c = 0; c < 3; c++)
                {
                    if (board[startRow + r, startCol + c] == num)
                        return false;
                }
            }

            return true;
        }

        // Find an empty cell (0). Returns true if found.
        private static bool FindEmptyCell(int[,] board, out int row, out int col)
        {
            for (int r = 0; r < 9; r++)
            {
                for (int c = 0; c < 9; c++)
                {
                    if (board[r, c] == 0)
                    {
                        row = r;
                        col = c;
                        return true;
                    }
                }
            }

            row = -1;
            col = -1;
            return false;
        }

        // Validate the current partially-filled board (no conflicts).
        public static bool IsValidBoard(int[,] board)
        {
            for (int row = 0; row < 9; row++)
            {
                for (int col = 0; col < 9; col++)
                {
                    int value = board[row, col];
                    if (value == 0)
                        continue;

                    // Temporarily clear the cell and check if re-inserting is legal
                    board[row, col] = 0;
                    bool valid = IsValid(board, row, col, value);
                    board[row, col] = value;

                    if (!valid)
                        return false;
                }
            }

            return true;
        }

        // Generate a completely filled, valid Sudoku board.
        public static int[,] GenerateFullBoard()
        {
            var board = new int[9, 9];
            FillBoard(board);
            return board;
        }

        // Recursive method similar to Solve but randomizes number order.
        private static bool FillBoard(int[,] board)
        {
            if (!FindEmptyCell(board, out int row, out int col))
            {
                return true; // full
            }

            int[] numbers = { 1, 2, 3, 4, 5, 6, 7, 8, 9 };
            Shuffle(numbers);

            foreach (int num in numbers)
            {
                if (IsValid(board, row, col, num))
                {
                    board[row, col] = num;
                    if (FillBoard(board))
                        return true;
                    board[row, col] = 0;
                }
            }

            return false;
        }

        private static void Shuffle(int[] array)
        {
            for (int i = array.Length - 1; i > 0; i--)
            {
                int j = _random.Next(i + 1);
                int temp = array[i];
                array[i] = array[j];
                array[j] = temp;
            }
        }

        // Generate a puzzle by removing cells from a full board.
        // 'clues' roughly controls how many numbers remain (higher = easier).
        public static int[,] GeneratePuzzle(int clues = 30)
        {
            int[,] full = GenerateFullBoard();
            int[,] puzzle = (int[,])full.Clone();

            int cellsToRemove = 81 - clues;
            cellsToRemove = Math.Max(0, Math.Min(81, cellsToRemove));

            while (cellsToRemove > 0)
            {
                int row = _random.Next(9);
                int col = _random.Next(9);

                if (puzzle[row, col] != 0)
                {
                    int backup = puzzle[row, col];
                    puzzle[row, col] = 0;

                    // Simple uniqueness check: ensure at least solvable.
                    int[,] copy = (int[,])puzzle.Clone();
                    if (!Solve(copy))
                    {
                        // If unsolvable after removal, revert
                        puzzle[row, col] = backup;
                    }
                    else
                    {
                        cellsToRemove--;
                    }
                }
            }

            return puzzle;
        }
    }
}   
