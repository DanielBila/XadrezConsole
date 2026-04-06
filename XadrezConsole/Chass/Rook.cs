using XadrezConsole.chess_board;
using XadrezConsole.chess_board.Enum;
namespace XadrezConsole.Chass
{
    internal class Rook : Piace
    {
        
        public Rook(ChessBoard chassboard, Color color) 
            : base(chassboard,color)
        {
        }

        override public string ToString()
        {
            return "R";
        }

    }
}
