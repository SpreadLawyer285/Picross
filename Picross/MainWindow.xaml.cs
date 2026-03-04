using Picross.Models;
using System;
using System.Collections.Generic;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Input;
using System.Windows.Media;
using System.Windows.Threading;

namespace Picross
{
    public partial class MainWindow : Window
    {
        private GameBoard _gameBoard;
        private DispatcherTimer _timer;
        private TimeSpan _elapsedTime;
        private bool _isHintMode = false;

        public MainWindow()
        {
            InitializeComponent();

            _timer = new DispatcherTimer();
            _timer.Interval = TimeSpan.FromSeconds(1);
            _timer.Tick += Timer_Tick;

            StartNewGame();
        }

        private void StartNewGame()
        {
            int size = int.Parse(((ComboBoxItem)SizeCombo.SelectedItem).Content.ToString());
            _gameBoard = new GameBoard(size);

            _elapsedTime = TimeSpan.Zero;
            TimeLabel.Content = "00:00";
            _timer.Start();

            DrawBoard();
        }

        private void DrawBoard()
        {
            GameGrid.Children.Clear();
            GameGrid.RowDefinitions.Clear();
            GameGrid.ColumnDefinitions.Clear();

            int size = _gameBoard.Size;

            for (int i = 0; i < size + 1; i++)
            {
                GameGrid.RowDefinitions.Add(new RowDefinition { Height = GridLength.Auto });
                GameGrid.ColumnDefinitions.Add(new ColumnDefinition { Width = GridLength.Auto });
            }

            for (int row = 0; row < size; row++)
            {
                var stackPanel = new StackPanel { Orientation = Orientation.Horizontal, HorizontalAlignment = HorizontalAlignment.Right };

                foreach (int hint in _gameBoard.RowHints[row])
                {
                    stackPanel.Children.Add(new Label
                    {
                        Content = hint.ToString(),
                        FontWeight = FontWeights.Bold,
                        Margin = new Thickness(2, 0, 2, 0)
                    });
                }

                Grid.SetRow(stackPanel, row + 1);
                Grid.SetColumn(stackPanel, 0);
                GameGrid.Children.Add(stackPanel);
            }

            for (int col = 0; col < size; col++)
            {
                var stackPanel = new StackPanel { Orientation = Orientation.Vertical, VerticalAlignment = VerticalAlignment.Bottom };

                foreach (int hint in _gameBoard.ColHints[col])
                {
                    stackPanel.Children.Add(new Label
                    {
                        Content = hint.ToString(),
                        FontWeight = FontWeights.Bold,
                        Margin = new Thickness(0, 2, 0, 2)
                    });
                }

                Grid.SetRow(stackPanel, 0);
                Grid.SetColumn(stackPanel, col + 1);
                GameGrid.Children.Add(stackPanel);
            }

            for (int row = 0; row < size; row++)
            {
                for (int col = 0; col < size; col++)
                {
                    var button = new Button
                    {
                        Width = 35,
                        Height = 35,
                        Margin = new Thickness(1),
                        Tag = new Tuple<int, int>(row, col)
                    };

                    button.Click += Cell_Click;
                    button.MouseRightButtonDown += Cell_RightClick;

                    UpdateButtonAppearance(button, _gameBoard.PlayerBoard[row, col]);

                    Grid.SetRow(button, row + 1);
                    Grid.SetColumn(button, col + 1);
                    GameGrid.Children.Add(button);
                }
            }
        }

        private void Cell_Click(object sender, RoutedEventArgs e)
        {
            
            var button = sender as Button;
            var pos = (Tuple<int, int>)button.Tag;
            int row = pos.Item1;
            int col = pos.Item2;

            if (_isHintMode)
            {
                int size = _gameBoard.Size;

                SolveRow(row);

                _isHintMode = false;
                return;
            }

            if (EditorModeCheck.IsChecked == true)
            {
                // Editor módban csak toggle fekete/fehér
                _gameBoard.Solution[row, col] = !_gameBoard.Solution[row, col];
                _gameBoard.CalculateHints(); // Hint frissítés
                DrawBoard();
                return;
            }

            // Játék módban a meglévő logika
            CellState newState;

            if (_gameBoard.PlayerBoard[row, col] == CellState.Filled)
                newState = CellState.Empty;
            else
                newState = CellState.Filled;

            if (!_gameBoard.IsCorrectMove(row, col, newState))
            {
                MessageBox.Show("Wrong move!", "Error", MessageBoxButton.OK, MessageBoxImage.Warning);
                return;
            }

            _gameBoard.PlayerBoard[row, col] = newState;
            UpdateButtonAppearance(button, newState);

            if (_gameBoard.CheckWin())
            {
                _timer.Stop();
                MessageBox.Show($"Congratulations! You won in {TimeLabel.Content}!", "Victory!", MessageBoxButton.OK, MessageBoxImage.Information);
            }
        }

        private void Cell_RightClick(object sender, MouseButtonEventArgs e)
        {
            e.Handled = true;

            var button = sender as Button;
            var pos = (Tuple<int, int>)button.Tag;
            int row = pos.Item1;
            int col = pos.Item2;

            if (EditorModeCheck.IsChecked == true)
            {
                // Editor módban X csak toggle a Solution-on
                _gameBoard.Solution[row, col] = !_gameBoard.Solution[row, col];
                _gameBoard.CalculateHints();
                DrawBoard();
                return;
            }

            // Játék módban a meglévő logika
            CellState newState;

            if (_gameBoard.PlayerBoard[row, col] == CellState.Marked)
                newState = CellState.Empty;
            else
                newState = CellState.Marked;

            _gameBoard.PlayerBoard[row, col] = newState;
            UpdateButtonAppearance(button, newState);
        }

        private void UpdateButtonAppearance(Button button, CellState state)
        {
            switch (state)
            {
                case CellState.Filled:
                    button.Background = Brushes.Black;
                    button.Content = "";
                    break;
                case CellState.Marked:
                    button.Background = Brushes.LightGray;
                    button.Content = "X";
                    button.Foreground = Brushes.Gray;
                    break;
                default: 
                    button.Background = Brushes.White;
                    button.Content = "";
                    break;
            }
        }

        private void Timer_Tick(object sender, EventArgs e)
        {
            _elapsedTime = _elapsedTime.Add(TimeSpan.FromSeconds(1));
            TimeLabel.Content = _elapsedTime.ToString(@"mm\:ss");
        }

        private void NewGameButton_Click(object sender, RoutedEventArgs e)
        {
            StartNewGame();
        }
        private void SaveButton_Click(object sender, RoutedEventArgs e)
        {
            var dialog = new Microsoft.Win32.SaveFileDialog();
            dialog.Filter = "Picross file (*.pic)|*.pic";

            if (dialog.ShowDialog() == true)
            {
                _gameBoard.SaveToFile(dialog.FileName);
            }
        }
        private void LoadButton_Click(object sender, RoutedEventArgs e)
        {
            var dialog = new Microsoft.Win32.OpenFileDialog();
            dialog.Filter = "Picross file (*.pic)|*.pic";

            if (dialog.ShowDialog() == true)
            {
                _gameBoard = GameBoard.LoadFromFile(dialog.FileName);
                DrawBoard();
            }
        }
        private void HintButton_Click(object sender, RoutedEventArgs e)
        {
            _isHintMode = true;
            MessageBox.Show("Click on a row or column to apply hint.");
        }
        private void SolveRow(int row)
        {
            for (int col = 0; col < _gameBoard.Size; col++)
            {
                if (_gameBoard.Solution[row, col])
                    _gameBoard.PlayerBoard[row, col] = CellState.Filled;
                else
                    _gameBoard.PlayerBoard[row, col] = CellState.Empty;
            }

            DrawBoard();
        }
        private void SolveColumn(int col)
        {
            for (int row = 0; row < _gameBoard.Size; row++)
            {
                if (_gameBoard.Solution[row, col])
                    _gameBoard.PlayerBoard[row, col] = CellState.Filled;
                else
                    _gameBoard.PlayerBoard[row, col] = CellState.Empty;
            }

            DrawBoard();
        }
    }
}