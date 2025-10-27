/*
* Class: CellModel
* Author: Aalaysha Gibson
* Course: CST-250 – Recursion / Flood Fill Activity
* Date: October 2025
* Description: Represents a single cell on the board with row/column and contents.
* Citation: Adapted from Grand Canyon University CST-250 Class Resource Guide.
*/

namespace FloodFillRecursion.Models
{
    internal class CellModel
    {
        public int Row { get; set; }
        public int Column { get; set; }
        public string Contents { get; set; }  // "E" empty, "W" wall, "F" filled

        public CellModel(int row, int column, string contents)
        {
            Row = row;
            Column = column;
            Contents = contents;
        }
    }
}
