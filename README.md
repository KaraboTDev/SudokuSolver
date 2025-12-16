# Sudoku Solver WPF App

A fully functional desktop Sudoku Solver built in C# using WPF.  
This app supports manual input, random puzzle generation, and automatic solving using a backtracking algorithm.

## 🎯 Features

- 9×9 Sudoku grid with clean UI
- Manual input with validation (only digits 1–9)
- Random puzzle generation with solvable boards
- Backtracking-based solver with full recursion
- Clear/Reset functionality
- User-friendly error messages
- MVVM-friendly architecture (UI separated from logic)

## 🧠 Architecture

- `MainWindow.xaml` – UI layout and controls
- `MainWindow.xaml.cs` – UI logic, board ↔ UI sync, button handlers
- `SudokuSolver.cs` – Core logic: solving, validation, puzzle generation

## 🧩 Algorithms

- **Backtracking Solver**  
  Recursively fills empty cells, checking row/column/box validity at each step.

- **Random Puzzle Generator**  
  Generates a full valid board, then removes numbers while keeping the puzzle solvable.

## 🛠 Technologies

- C#  
- WPF  
- .NET  
- MVVM-friendly structure

## 🚀 How to Run

1. Clone the repo  
2. Open in Visual Studio  
3. Build and run the project  
4. Use the buttons to generate, solve, or clear puzzles



## 📄 License

MIT License – free to use, modify, and share.


