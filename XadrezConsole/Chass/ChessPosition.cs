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
        public string ToPosition(Char column,int line)
        {
            return  new Position(8 - line, column - 'a').ToString();
        }   
        override public string ToString()
        {
            return $"{Column}{Line}";
        }
    }
}
