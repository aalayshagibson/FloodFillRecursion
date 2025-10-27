/*
* Program: FloodFillRecursion
* Author: Aalaysha Gibson
* Course: CST-250 – Recursion / Flood Fill Activity
* Date: October 2025
* Description: Demonstrates flood fill recursion on a generated board.
* Citation: Adapted from Grand Canyon University CST-250 Class Resource Guide.
*/

using System;
using System.Threading;
using FloodFillRecursion.Models;

namespace FloodFillRecursion
{
    internal class Program
    {
        static void Main(string[] args)
        {
            // 1. Initialize board (20x20, 3 wall shapes)
            BoardModel board = new BoardModel(size: 20, numShapes: 3);

            // 2. Print the board before fill
            Console.Clear();
            Utility.PrintBoard(board);

            // 3. Ask user for starting coordinates
            Console.WriteLine();
            int startRow = Utility.ReadIntFromConsole("Enter start row: ");
            int startCol = Utility.ReadIntFromConsole("Enter start column: ");

            // 4. Start flood fill
            Console.WriteLine("\nStarting flood fill...\n");
            board = Utility.FloodFill(board, startRow, startCol);

            // 5. Final board
            Console.WriteLine("\nFinal board after flood fill:\n");
            Utility.PrintBoard(board);

            Console.WriteLine("\nPress any key to exit...");
            Console.ReadKey();
        }
    }

    // ================================================================
    // Utility class: printing, reading input, flood fill algorithm
    // ================================================================
    public static class Utility
    {
        /// <summary>
        /// Prints the board grid with colors and coordinates.
        /// </summary>
        internal static void PrintBoard(BoardModel board)
        {
            Console.ForegroundColor = ConsoleColor.White;
            Console.Write("   "); // spacing for column numbers

            for (int c = 0; c < board.Size; c++)
                Console.Write($"{c,2} ");
            Console.WriteLine();

            for (int r = 0; r < board.Size; r++)
            {
                Console.ForegroundColor = ConsoleColor.White;
                Console.Write($"{r,2} ");

                for (int c = 0; c < board.Size; c++)
                {
                    string val = board.Grid[r, c].Contents;

                    if (val == "W")
                    {
                        Console.ForegroundColor = ConsoleColor.Yellow;
                        Console.Write("██ ");
                    }
                    else if (val == "F")
                    {
                        Console.ForegroundColor = ConsoleColor.Cyan;
                        Console.Write("▒▒ ");
                    }
                    else
                    {
                        Console.ForegroundColor = ConsoleColor.DarkGray;
                        Console.Write(".  ");
                    }
                }
                Console.WriteLine();
            }
            Console.ResetColor();
        }

        /// <summary>
        /// Reads integer input from console with validation.
        /// </summary>
        internal static int ReadIntFromConsole(string prompt)
        {
            int value;
            Console.ForegroundColor = ConsoleColor.White;
            Console.Write(prompt);
            Console.ResetColor();

            while (!int.TryParse(Console.ReadLine(), out value))
            {
                Console.ForegroundColor = ConsoleColor.Red;
                Console.Write("Invalid input. Enter an integer: ");
                Console.ResetColor();
            }

            return value;
        }

        /// <summary>
        /// Performs recursive flood fill starting at (row,col).
        /// "F" marks filled cells; recursion goes N, E, S, W.
        /// </summary>
        internal static BoardModel FloodFill(BoardModel board, int row, int col)
        {
            int sleep = 50; // milliseconds delay for animation

            Console.ForegroundColor = ConsoleColor.White;
            Console.WriteLine($"Visiting cell ({row},{col})...");
            Thread.Sleep(sleep);

            // --- Bounds check ---
            if (row < 0 || col < 0 || row >= board.Size || col >= board.Size)
            {
                Console.ForegroundColor = ConsoleColor.DarkRed;
                Console.WriteLine($"Out of bounds ({row},{col}). Returning.");
                Console.ResetColor();
                Thread.Sleep(sleep);
                return board;
            }

            // --- Stop on wall or filled ---
            string cell = board.Grid[row, col].Contents;
            if (cell == "W")
            {
                Console.ForegroundColor = ConsoleColor.Yellow;
                Console.WriteLine($"Hit wall at ({row},{col}). Returning.");
                Console.ResetColor();
                Thread.Sleep(sleep);
                return board;
            }
            if (cell == "F")
            {
                Console.ForegroundColor = ConsoleColor.Cyan;
                Console.WriteLine($"Already filled ({row},{col}). Returning.");
                Console.ResetColor();
                Thread.Sleep(sleep);
                return board;
            }

            // --- Fill this cell ---
            board.Grid[row, col].Contents = "F";
            Console.ForegroundColor = ConsoleColor.Cyan;
            Console.WriteLine($"Filling cell ({row},{col})");
            Console.ResetColor();
            Thread.Sleep(sleep);

            // Clear and redraw board for visual effect
            Console.Clear();
            PrintBoard(board);

            // --- Recursive calls N, E, S, W ---
            Console.ForegroundColor = ConsoleColor.DarkGray;
            Console.WriteLine($"Recurse North from ({row},{col})"); Console.ResetColor();
            board = FloodFill(board, row - 1, col);

            Console.ForegroundColor = ConsoleColor.DarkGray;
            Console.WriteLine($"Recurse East from ({row},{col})"); Console.ResetColor();
            board = FloodFill(board, row, col + 1);

            Console.ForegroundColor = ConsoleColor.DarkGray;
            Console.WriteLine($"Recurse South from ({row},{col})"); Console.ResetColor();
            board = FloodFill(board, row + 1, col);

            Console.ForegroundColor = ConsoleColor.DarkGray;
            Console.WriteLine($"Recurse West from ({row},{col})"); Console.ResetColor();
            board = FloodFill(board, row, col - 1);

            return board;
        }
    }
}
