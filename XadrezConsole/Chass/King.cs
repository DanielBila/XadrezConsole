using XadrezConsole.chess_board;
using XadrezConsole.chess_board.Enum;
namespace XadrezConsole.Chass
{
    internal class King : Piace
    {
        private readonly ChessMatch _match;

        public King(ChessBoard chassboard, Color color, ChessMatch match)
            : base(chassboard, color)
        {
            _match = match;
        }

        private bool IsRookForCastling(Position position)
        {
            if (!ChessBoard.validation(position))
            {
                return false;
            }
            Piace? p = ChessBoard.piace(position);
            return p is Rook && p.Color == Color && p.MoveCount == 0;
        }

        private bool IsFree(int x, int y)
        {
            return ChessBoard.piace(x, y) == null;
        }

        private bool IsSafe(int x, int y)
        {
            return !_match.IsSquareAttacked(new Position(x, y), ChessMatch.Adversary(Color));
        }

        public override bool[,] PossibleMovement()
        {
            bool[,] mat = new bool[ChessBoard.Lines, ChessBoard.Columns];

            // N, NE, E, SE, S, SW, W, NW
            int[,] directions = { { -1, 0 }, { -1, 1 }, { 0, 1 }, { 1, 1 }, { 1, 0 }, { 1, -1 }, { 0, -1 }, { -1, -1 } };
            for (int i = 0; i < directions.GetLength(0); i++)
            {
                Position position = new Position(Position.x + directions[i, 0], Position.y + directions[i, 1]);
                if (ChessBoard.validation(position) && CanMove(position))
                {
                    mat[position.x, position.y] = true;
                }
            }

            // Castling: king never moved and is not in check.
            int x = Position.x;
            int y = Position.y;
            if (MoveCount == 0 && IsSafe(x, y))
            {
                // Short castling (king side)
                if (IsRookForCastling(new Position(x, y + 3))
                    && IsFree(x, y + 1) && IsFree(x, y + 2)
                    && IsSafe(x, y + 1) && IsSafe(x, y + 2))
                {
                    mat[x, y + 2] = true;
                }
                // Long castling (queen side)
                if (IsRookForCastling(new Position(x, y - 4))
                    && IsFree(x, y - 1) && IsFree(x, y - 2) && IsFree(x, y - 3)
                    && IsSafe(x, y - 1) && IsSafe(x, y - 2))
                {
                    mat[x, y - 2] = true;
                }
            }

            return mat;
        }

        override public string ToString()
        {
            return "K";
        }
    }
}
