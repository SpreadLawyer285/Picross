using Picross.Models;
using PicrossGame.Models;
using System;
using System.Collections.Generic;
using System.Collections.ObjectModel;
using System.ComponentModel;
using System.Linq;
using System.Runtime.CompilerServices;
using System.Windows.Input;
using System.Windows.Threading;

namespace PicrossGame.ViewModels
{
    public class GameViewModel : INotifyPropertyChanged
    {
        private GameBoard _gameBoard;
        private DispatcherTimer _timer;
        private TimeSpan _elapsedTime;
        private bool _isGameActive;
        private int _selectedSize;
        private const int MaxErrors = 3;

        public ObservableCollection<int> AvailableSizes { get; } =
            new ObservableCollection<int> { 5, 10, 15, 20 };

        public int SelectedSize
        {
            get => _selectedSize;
            set
            {
                if (_selectedSize != value)
                {
                    _selectedSize = value;
                    OnPropertyChanged();
                    NewGameCommand.Execute(null);
                }
            }
        }

        public ObservableCollection<Cell> Cells => _gameBoard?.Cells;

        public List<List<int>> RowHints => _gameBoard?.RowHints;

        public List<List<int>> ColumnHints => _gameBoard?.ColumnHints;

        private string _timeDisplay = "00:00";
        public string TimeDisplay
        {
            get => _timeDisplay;
            set
            {
                _timeDisplay = value;
                OnPropertyChanged();
            }
        }

        private int _errorCount;
        public int ErrorCount
        {
            get => _errorCount;
            set
            {
                _errorCount = value;
                OnPropertyChanged();

                if (_errorCount >= MaxErrors && _isGameActive)
                {
                    _isGameActive = false;
                    _timer.Stop();
                    System.Windows.MessageBox.Show($"Játék vége! Túl sok hiba ({MaxErrors}).", "Game Over");
                }
            }
        }

        public ICommand CellClickCommand { get; }
        public ICommand NewGameCommand { get; }

        public GameViewModel()
        {
            CellClickCommand = new RelayCommand(ExecuteCellClick, CanExecuteCellClick);
            NewGameCommand = new RelayCommand(ExecuteNewGame);

            _selectedSize = 5;
            InitializeTimer();
            ExecuteNewGame(null);
        }

        private void InitializeTimer()
        {
            _timer = new DispatcherTimer();
            _timer.Interval = TimeSpan.FromSeconds(1);
            _timer.Tick += Timer_Tick;
        }

        private void Timer_Tick(object sender, EventArgs e)
        {
            _elapsedTime = _elapsedTime.Add(TimeSpan.FromSeconds(1));
            TimeDisplay = _elapsedTime.ToString(@"mm\:ss");
        }

        private void ExecuteNewGame(object parameter)
        {
            _gameBoard = new GameBoard(_selectedSize);
            _elapsedTime = TimeSpan.Zero;
            TimeDisplay = "00:00";
            ErrorCount = 0;
            _isGameActive = true;

            OnPropertyChanged(nameof(Cells));
            OnPropertyChanged(nameof(RowHints));
            OnPropertyChanged(nameof(ColumnHints));

            _timer.Start();
        }

        private bool CanExecuteCellClick(object parameter)
        {
            return _isGameActive && parameter is Cell;
        }

        private void ExecuteCellClick(object parameter)
        {
            if (!_isGameActive) return;

            var cell = parameter as Cell;
            if (cell == null) return;

            var mouseButton = GetMouseButton();

            switch (mouseButton)
            {
                case MouseButton.Left:
                    HandleLeftClick(cell);
                    break;

                case MouseButton.Right:
                    HandleRightClick(cell);
                    break;
            }

            // Ellenőrizzük a győzelmet
            if (_gameBoard.IsGameComplete() && _isGameActive)
            {
                _isGameActive = false;
                _timer.Stop();
                System.Windows.MessageBox.Show($"Gratulálok! Megoldottad a feladatot {TimeDisplay} idő alatt!", "Győzelem");
            }
        }

        private void HandleLeftClick(Cell cell)
        {
            if (cell.State == CellState.Filled || cell.State == CellState.Wrong)
            {
                cell.State = CellState.Empty;
            }
            else if (cell.State == CellState.Empty || cell.State == CellState.Marked)
            {
                CellState newState = CellState.Filled;
                if (!_gameBoard.CheckCell(cell.Row, cell.Column, newState))
                {
                    newState = CellState.Wrong;
                    ErrorCount++;
                }

                cell.State = newState;
            }
        }

        private void HandleRightClick(Cell cell)
        {
            if (cell.State == CellState.Marked)
            {
                cell.State = CellState.Empty;
            }
            else if (cell.State == CellState.Empty)
            {
                cell.State = CellState.Marked;
            }
        }

        private MouseButton GetMouseButton()
        {
            if (System.Windows.Input.Keyboard.IsKeyDown(Key.LeftCtrl) ||
                System.Windows.Input.Keyboard.IsKeyDown(Key.RightCtrl))
            {
                return MouseButton.Right;
            }

            // Alapértelmezetten bal egérgomb
            return MouseButton.Left;
        }

        private enum MouseButton
        {
            Left,
            Right
        }

        public event PropertyChangedEventHandler PropertyChanged;

        protected void OnPropertyChanged([CallerMemberName] string name = null)
        {
            PropertyChanged?.Invoke(this, new PropertyChangedEventArgs(name));
        }
    }
}