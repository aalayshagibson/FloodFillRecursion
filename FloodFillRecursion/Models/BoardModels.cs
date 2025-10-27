/*
* Class: BoardModel
* Author: Aalaysha Gibson
* Course: CST-250 – Recursion / Flood Fill Activity
* Date: October 2025
* Description: Holds a 2D array of CellModels and generates random wall shapes.
* Citation: Adapted from Grand Canyon University CST-250 Class Resource Guide.
*/

using System;

namespace FloodFillRecursion.Models
{
    internal class BoardModel
    {
        public int Size { get; set; }
        public CellModel[,] Grid { get; set; }
        public int NumShapes { get; set; }

        public BoardModel(int size, int numShapes)
        {
            Size = size;
            NumShapes = numShapes;
            Grid = new CellModel[Size, Size];

            // Fill grid with empty cells
            for (int r = 0; r < Size; r++)
            {
                for (int c = 0; c < Size; c++)
                {
                    Grid[r, c] = new CellModel(r, c, "E");
                }
            }

            PlaceShapes();  // private wall placement method
        }

        /// <summary>
        /// Places random square wall shapes ("W") on the board.
        /// </summary>
        private void PlaceShapes()
        {
            Random rand = new Random();
            int squareSize = Size / 4;
            int row, col;

            for (int s = 0; s < NumShapes; s++)
            {
                row = rand.Next(0, Size - squareSize + 1);
                col = rand.Next(0, Size - squareSize + 1);

                for (int r = row; r < row + squareSize; r++)
                {
                    for (int c = col; c < col + squareSize; c++)
                    {
                        bool border =
                            r == row || r == row + squareSize - 1 ||
                            c == col || c == col + squareSize - 1;

                        if (border && r < Size && c < Size)
                            Grid[r, c].Contents = "W";
                    }
                }
            }
        }
    }
}

