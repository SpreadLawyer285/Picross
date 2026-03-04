using Picross.Models;
using System;
using System;
using System.Collections.Generic;
using System.Collections.Generic;
using System.Collections.ObjectModel;
using System.Linq;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System;
using System.Collections.Generic;

namespace Picross.Models
{
    public class GameBoard
    {
        private Random _random = new Random();

        public int Size { get; set; }
        public bool[,] Solution { get; set; }
        public CellState[,] PlayerBoard { get; set; }
        public List<int>[] RowHints { get; set; }
        public List<int>[] ColHints { get; set; }

        public GameBoard(int size)
        {
            Size = size;
            Solution = new bool[size, size];
            PlayerBoard = new CellState[size, size];

            GenerateSolution();
            CalculateHints();
        }

        private void GenerateSolution()
        {
            for (int row = 0; row < Size; row++)
            {
                for (int col = 0; col < Size; col++)
                {
                    Solution[row, col] = _random.NextDouble() > 0.5;
                }
            }
        }

        private void CalculateHints()
        {
            RowHints = new List<int>[Size];
            ColHints = new List<int>[Size];

            for (int row = 0; row < Size; row++)
            {
                RowHints[row] = new List<int>();
                int count = 0;

                for (int col = 0; col < Size; col++)
                {
                    if (Solution[row, col])
                    {
                        count++;
                    }
                    else if (count > 0)
                    {
                        RowHints[row].Add(count);
                        count = 0;
                    }
                }

                if (count > 0)
                    RowHints[row].Add(count);

                if (RowHints[row].Count == 0)
                    RowHints[row].Add(0);
            }

            for (int col = 0; col < Size; col++)
            {
                ColHints[col] = new List<int>();
                int count = 0;

                for (int row = 0; row < Size; row++)
                {
                    if (Solution[row, col])
                    {
                        count++;
                    }
                    else if (count > 0)
                    {
                        ColHints[col].Add(count);
                        count = 0;
                    }
                }

                if (count > 0)
                    ColHints[col].Add(count);

                if (ColHints[col].Count == 0)
                    ColHints[col].Add(0);
            }
        }

        public bool CheckWin()
        {
            for (int row = 0; row < Size; row++)
            {
                for (int col = 0; col < Size; col++)
                {
                    if (Solution[row, col] && PlayerBoard[row, col] != CellState.Filled)
                        return false;

                    if (!Solution[row, col] && PlayerBoard[row, col] == CellState.Filled)
                        return false;
                }
            }
            return true;
        }

        public bool IsCorrectMove(int row, int col, CellState newState)
        {
            if (newState == CellState.Filled)
                return Solution[row, col];

            return true;
        }
    }
}