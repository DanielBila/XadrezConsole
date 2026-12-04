using XadrezConsole.chess_board;
using XadrezConsole.chess_board.Enum;
namespace XadrezConsole.Chass
{
    internal class Queen : Piace
    {
        public Queen(ChessBoard chassboard, Color color)
            : base(chassboard, color)
        {
        }

        public override bool[,] PossibleMovement()
        {
            bool[,] mat = new bool[ChessBoard.Lines, ChessBoard.Columns];
            // Rook directions
            Slide(mat, -1, 0);
            Slide(mat, 1, 0);
            Slide(mat, 0, 1);
            Slide(mat, 0, -1);
            // Bishop directions
            Slide(mat, -1, 1);
            Slide(mat, 1, 1);
            Slide(mat, 1, -1);
            Slide(mat, -1, -1);
            return mat;
        }

        override public string ToString()
        {
            return "Q";
        }
    }
}
