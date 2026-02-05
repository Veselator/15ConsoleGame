using System.Text;

namespace Fifteen
{
    internal class GridPrinter
    {
        private const string SpecialCharacter = "X";

        public static void PrintGrid(Grid grid, string beforeLine = "   ")
        {
            StringBuilder sb = new StringBuilder();

            StringBuilder[] lines = new StringBuilder[3];

            for (int i = 0; i < lines.Length; i++)
            {
                lines[i] = new StringBuilder();
            }

            for (int y = 0; y < grid.Size; y++)
            {
                lines[0].Append(beforeLine + "▓");
                lines[1].Append(beforeLine + "║");
                lines[2].Append(beforeLine + "▓");

                for (int x = 0; x < grid.Size; x++)
                {
                    lines[0].Append("══▓");

                    Piece curPiece = grid[x, y];
                    string s = String.Empty;

                    if (curPiece.IsTarget) s = $"\x1b[38;2;87;106;255m{SpecialCharacter,2}\x1b[0m║";
                    else if (curPiece.DoesFitCorrectly) s = $"\x1b[38;2;0;255;0m{curPiece.ID + 1,2}\x1b[0m║";
                    else s = $"\x1b[38;2;180;0;0m{curPiece.ID + 1, 2}\x1b[0m║";

                    lines[1].Append(s);
                    lines[2].Append("══▓");
                }

                sb.AppendLine(lines[0].ToString());
                sb.AppendLine(lines[1].ToString());
                if(y == grid.Size - 1) sb.AppendLine(lines[2].ToString());

                lines[0].Clear();
                lines[1].Clear();
                lines[2].Clear();
            }

            Console.WriteLine(sb.ToString());
        }
    }
}
