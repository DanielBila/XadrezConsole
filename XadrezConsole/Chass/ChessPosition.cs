using XadrezConsole.chess_board;
namespace XadrezConsole.Chass
{
    internal class ChessPosition
    {
        public char Column { get; set; }
        public int Line { get; set; }

        public ChessPosition(char column, int line)
        {
            Column = column;
            Line = line;
        }

        // Converts chess notation (e.g. "e2") into a matrix position.
        public Position ToPosition()
        {
            return new Position(8 - Line, Column - 'a');
        }

        override public string ToString()
        {
            return $"{Column}{Line}";
        }
    }
}
