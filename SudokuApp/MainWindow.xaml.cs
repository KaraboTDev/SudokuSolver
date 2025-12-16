using System.Text;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Data;
using System.Windows.Documents;
using System.Windows.Input;
using System.Windows.Media;
using System.Windows.Media.Imaging;
using System.Windows.Navigation;
using System.Windows.Shapes;

namespace SudokuApp
{
    /// <summary>
    /// Interaction logic for MainWindow.xaml
    /// </summary>
    public partial class MainWindow : Window
    {
        private TextBox[,] _textBoxes = new TextBox[9, 9];
        private int[,] _board = new int[9, 9];

        public MainWindow()
        {
            InitializeComponent();
            CreateSudokuGrid();
        }

        private void CreateSudokuGrid()
        {
            // Define 9 rows and 9 columns
            for (int i = 0; i < 9; i++)
            {
                SudokuGrid.RowDefinitions.Add(new RowDefinition());
                SudokuGrid.ColumnDefinitions.Add(new ColumnDefinition());
            }

            for (int row = 0; row < 9; row++)
            {
                for (int col = 0; col < 9; col++)
                {
                    var tb = new TextBox
                    {
                        FontSize = 18,
                        HorizontalContentAlignment = HorizontalAlignment.Center,
                        VerticalContentAlignment = VerticalAlignment.Center,
                        MaxLength = 1,
                        Margin = new Thickness(1),
                    };

                    // Optional: Bold thicker borders around 3×3 boxes
                    var thick = new Thickness(
                        left: col % 3 == 0 ? 2 : 0.5,
                        top: row % 3 == 0 ? 2 : 0.5,
                        right: (col + 1) % 3 == 0 ? 2 : 0.5,
                        bottom: (row + 1) % 3 == 0 ? 2 : 0.5
                    );
                    tb.BorderThickness = thick;

                    // Only allow digits 1-9
                    tb.PreviewTextInput += TextBox_PreviewTextInput;
                    DataObject.AddPastingHandler(tb, TextBox_Pasting);

                    Grid.SetRow(tb, row);
                    Grid.SetColumn(tb, col);
                    SudokuGrid.Children.Add(tb);

                    _textBoxes[row, col] = tb;
                }
            }
        }

        private void TextBox_PreviewTextInput(object sender, TextCompositionEventArgs e)
        {
            // Allow only digits 1–9
            if (!int.TryParse(e.Text, out int value) || value < 1 || value > 9)
            {
                e.Handled = true;
            }
        }

        private void TextBox_Pasting(object sender, DataObjectPastingEventArgs e)
        {
            if (e.DataObject.GetDataPresent(typeof(string)))
            {
                string text = (string)e.DataObject.GetData(typeof(string));
                if (text.Length != 1 || !int.TryParse(text, out int value) || value < 1 || value > 9)
                {
                    e.CancelCommand();
                }
            }
            else
            {
                e.CancelCommand();
            }
        }

        private bool ReadBoardFromUI(out string errorMessage)
        {
            errorMessage = string.Empty;
            Array.Clear(_board, 0, _board.Length);

            for (int row = 0; row < 9; row++)
            {
                for (int col = 0; col < 9; col++)
                {
                    string text = _textBoxes[row, col].Text.Trim();
                    if (string.IsNullOrEmpty(text))
                    {
                        _board[row, col] = 0; // 0 means empty
                    }
                    else
                    {
                        if (!int.TryParse(text, out int value) || value < 1 || value > 9)
                        {
                            errorMessage = $"Invalid value at row {row + 1}, column {col + 1}.";
                            return false;
                        }

                        _board[row, col] = value;
                    }
                }
            }

            return true;
        }

        private void WriteBoardToUI()
        {
            for (int row = 0; row < 9; row++)
            {
                for (int col = 0; col < 9; col++)
                {
                    int value = _board[row, col];
                    _textBoxes[row, col].Text = value == 0 ? string.Empty : value.ToString();
                }
            }
        }

        private void SolveButton_Click(object sender, RoutedEventArgs e)
        {
            if (!ReadBoardFromUI(out string error))
            {
                MessageBox.Show(error, "Input Error", MessageBoxButton.OK, MessageBoxImage.Warning);
                return;
            }

            // Validate current board state (no conflicts)
            if (!SudokuSolver.IsValidBoard(_board))
            {
                MessageBox.Show("The current board has conflicts. Please fix them before solving.",
                                "Invalid Sudoku", MessageBoxButton.OK, MessageBoxImage.Warning);
                return;
            }

            // Try to solve
            int[,] boardCopy = (int[,])_board.Clone();
            if (SudokuSolver.Solve(boardCopy))
            {
                _board = boardCopy;
                WriteBoardToUI();
            }
            else
            {
                MessageBox.Show("No solution exists for this Sudoku.",
                                "Unsolvable", MessageBoxButton.OK, MessageBoxImage.Information);
            }
        }

        private void RandomButton_Click(object sender, RoutedEventArgs e)
        {
            // Choose difficulty by clues: e.g., 35 easy, 30 medium, 25 hard
            int[,] puzzle = SudokuSolver.GeneratePuzzle(clues: 32);
            _board = puzzle;
            WriteBoardToUI();
        }

        private void ClearButton_Click(object sender, RoutedEventArgs e)
        {
            Array.Clear(_board, 0, _board.Length);
            WriteBoardToUI();
        }
    }
}