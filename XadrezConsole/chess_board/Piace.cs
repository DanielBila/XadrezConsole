using XadrezConsole.chess_board.Enum;

namespace XadrezConsole.chess_board
{
    abstract class Piace
    {
        public Position Position { get; set; }
        public Color Color { get; set; }
        public int MoveCount { get; set; }
        public ChessBoard ChessBoard { get; set; }

        public Piace(ChessBoard chessBoard, Color color)
        {
            Position = null!;
            Color = color;
            MoveCount = 0;
            ChessBoard = chessBoard;
        }

        public void IncrementMoveCount()
        {
            MoveCount++;
        }

        public void DecrementMoveCount()
        {
            MoveCount--;
        }

        // True if the piece has at least one possible move.
        public bool HasPossibleMoves()
        {
            bool[,] mat = PossibleMovement();
            for (int i = 0; i < ChessBoard.Lines; i++)
            {
                for (int j = 0; j < ChessBoard.Columns; j++)
                {
                    if (mat[i, j])
                    {
                        return true;
                    }
                }
            }
            return false;
        }

        public bool CanMoveTo(Position position)
        {
            return PossibleMovement()[position.x, position.y];
        }

        // The square is free or occupied by an opponent piece.
        protected bool CanMove(Position position)
        {
            Piace? p = ChessBoard.piace(position);
            return p == null || p.Color != Color;
        }

        // Marks every square in a straight line (dx, dy) until it hits a piece or the edge.
        protected void Slide(bool[,] mat, int dx, int dy)
        {
            Position position = new Position(Position.x + dx, Position.y + dy);
            while (ChessBoard.validation(position) && CanMove(position))
            {
                mat[position.x, position.y] = true;
                if (ChessBoard.piace(position) != null)
                {
                    break;
                }
                position.SetValues(position.x + dx, position.y + dy);
            }
        }

        public abstract bool[,] PossibleMovement();
    }
}
