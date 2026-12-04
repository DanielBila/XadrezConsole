using XadrezConsole.chess_board;
using XadrezConsole.chess_board.Enum;
namespace XadrezConsole.Chass
{
    internal class Knight : Piace
    {
        public Knight(ChessBoard chassboard, Color color)
            : base(chassboard, color)
        {
        }

        public override bool[,] PossibleMovement()
        {
            bool[,] mat = new bool[ChessBoard.Lines, ChessBoard.Columns];

            int[,] jumps = { { -2, -1 }, { -2, 1 }, { -1, 2 }, { 1, 2 }, { 2, 1 }, { 2, -1 }, { 1, -2 }, { -1, -2 } };
            for (int i = 0; i < jumps.GetLength(0); i++)
            {
                Position position = new Position(Position.x + jumps[i, 0], Position.y + jumps[i, 1]);
                if (ChessBoard.validation(position) && CanMove(position))
                {
                    mat[position.x, position.y] = true;
                }
            }
            return mat;
        }

        override public string ToString()
        {
            return "N";
        }
    }
}
