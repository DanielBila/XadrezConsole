using XadrezConsole.chess_board;
using XadrezConsole.chess_board.Enum;

namespace XadrezConsole.Chass
{
    internal class King : Piace
    {


        public King(ChessBoard chassboard, Color color)
            : base(chassboard, color)
        {
        }


        override public string ToString()
        {
            return "K";


        }
    }
}
