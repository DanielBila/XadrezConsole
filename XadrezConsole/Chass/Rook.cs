using XadrezConsole.chess_board;
using XadrezConsole.chess_board.Enum;
namespace XadrezConsole.Chass
{
    internal class Rook : Piace
    {
        public Rook(ChessBoard chassboard, Color color)
            : base(chassboard, color)
        {
        }

        public override bool[,] PossibleMovement()
        {
            bool[,] mat = new bool[ChessBoard.Lines, ChessBoard.Columns];
            Slide(mat, -1, 0); // North
            Slide(mat, 1, 0);  // South
            Slide(mat, 0, 1);  // East
            Slide(mat, 0, -1); // West
            return mat;
        }

        override public string ToString()
        {
            return "R";
        }
    }
}
