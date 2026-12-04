using XadrezConsole.chess_board;
using XadrezConsole.chess_board.Enum;
namespace XadrezConsole.Chass
{
    internal class Pawn : Piace
    {
        private readonly ChessMatch _match;

        public Pawn(ChessBoard chassboard, Color color, ChessMatch match)
            : base(chassboard, color)
        {
            _match = match;
        }

        // White moves up the matrix (x decreases), black moves down.
        public int Direction => Color == Color.Write ? -1 : 1;

        private bool HasEnemy(Position position)
        {
            Piace? p = ChessBoard.piace(position);
            return p != null && p.Color != Color;
        }

        private bool IsFree(Position position)
        {
            return ChessBoard.piace(position) == null;
        }

        public override bool[,] PossibleMovement()
        {
            bool[,] mat = new bool[ChessBoard.Lines, ChessBoard.Columns];
            int x = Position.x;
            int y = Position.y;

            // One square forward
            Position oneStep = new Position(x + Direction, y);
            if (ChessBoard.validation(oneStep) && IsFree(oneStep))
            {
                mat[oneStep.x, oneStep.y] = true;

                // Two squares forward on the first move
                Position twoSteps = new Position(x + 2 * Direction, y);
                if (MoveCount == 0 && ChessBoard.validation(twoSteps) && IsFree(twoSteps))
                {
                    mat[twoSteps.x, twoSteps.y] = true;
                }
            }

            // Diagonal captures
            foreach (int dy in new[] { -1, 1 })
            {
                Position diagonal = new Position(x + Direction, y + dy);
                if (ChessBoard.validation(diagonal) && HasEnemy(diagonal))
                {
                    mat[diagonal.x, diagonal.y] = true;
                }
            }

            // En passant
            int enPassantLine = Color == Color.Write ? 3 : 4;
            if (x == enPassantLine)
            {
                foreach (int dy in new[] { -1, 1 })
                {
                    Position side = new Position(x, y + dy);
                    if (ChessBoard.validation(side) && HasEnemy(side)
                        && ChessBoard.piace(side) == _match.VulnerableEnPassant)
                    {
                        mat[x + Direction, y + dy] = true;
                    }
                }
            }

            return mat;
        }

        override public string ToString()
        {
            return "P";
        }
    }
}
