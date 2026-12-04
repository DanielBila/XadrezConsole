using XadrezConsole.chess_board;
using XadrezConsole.chess_board.Enum;
namespace XadrezConsole.Chass
{
    internal class Bishop : Piace
    {
        public Bishop(ChessBoard chassboard, Color color)
            : base(chassboard, color)
        {
        }

        public override bool[,] PossibleMovement()
        {
            bool[,] mat = new bool[ChessBoard.Lines, ChessBoard.Columns];
            Slide(mat, -1, 1);  // North East
            Slide(mat, 1, 1);   // South East
            Slide(mat, 1, -1);  // South West
            Slide(mat, -1, -1); // North West
            return mat;
        }

        override public string ToString()
        {
            return "B";
        }
    }
}
