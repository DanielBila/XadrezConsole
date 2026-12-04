using XadrezConsole.chess_board;
using XadrezConsole.chess_board.Enum;
using XadrezConsole.chess_board.Exception;
namespace XadrezConsole.Chass
{
    internal class ChessMatch
    {
        public ChessBoard Board { get; private set; }
        public int Turn { get; private set; }
        public Color CurrentPlayer { get; private set; }
        public bool Finished { get; private set; }
        public bool Check { get; private set; }
        public bool Checkmate { get; private set; }
        public bool Stalemate { get; private set; }
        public Piace? VulnerableEnPassant { get; private set; }

        private readonly HashSet<Piace> _pieces = new HashSet<Piace>();
        private readonly HashSet<Piace> _captured = new HashSet<Piace>();

        public ChessMatch()
        {
            Board = new ChessBoard(8, 8);
            Turn = 1;
            CurrentPlayer = Color.Write;
            Finished = false;
            Check = false;
            VulnerableEnPassant = null;
            PutPieces();
        }

        public static Color Adversary(Color color)
        {
            return color == Color.Write ? Color.Black : Color.Write;
        }

        public HashSet<Piace> CapturedPieces(Color color)
        {
            return _captured.Where(p => p.Color == color).ToHashSet();
        }

        public HashSet<Piace> PiecesInGame(Color color)
        {
            return _pieces.Where(p => p.Color == color && !_captured.Contains(p)).ToHashSet();
        }

        // Moves the piece without any rule validation. Returns the captured piece (if any).
        private Piace? ExecuteMove(Position origin, Position destination)
        {
            Piace p = Board.RemovePiace(origin)!;
            p.IncrementMoveCount();
            Piace? captured = Board.RemovePiace(destination);
            Board.PutPiace(p, destination);
            if (captured != null)
            {
                _captured.Add(captured);
            }

            // Short castling: move the rook too
            if (p is King && destination.y == origin.y + 2)
            {
                Piace rook = Board.RemovePiace(new Position(origin.x, origin.y + 3))!;
                rook.IncrementMoveCount();
                Board.PutPiace(rook, new Position(origin.x, origin.y + 1));
            }

            // Long castling: move the rook too
            if (p is King && destination.y == origin.y - 2)
            {
                Piace rook = Board.RemovePiace(new Position(origin.x, origin.y - 4))!;
                rook.IncrementMoveCount();
                Board.PutPiace(rook, new Position(origin.x, origin.y - 1));
            }

            // En passant: pawn moved diagonally to an empty square
            if (p is Pawn && origin.y != destination.y && captured == null)
            {
                Position capturedPosition = new Position(origin.x, destination.y);
                captured = Board.RemovePiace(capturedPosition);
                if (captured != null)
                {
                    _captured.Add(captured);
                }
            }

            return captured;
        }

        // Reverts a move done by ExecuteMove.
        private void UndoMove(Position origin, Position destination, Piace? captured)
        {
            Piace p = Board.RemovePiace(destination)!;
            p.DecrementMoveCount();
            if (captured != null)
            {
                Board.PutPiace(captured, destination);
                _captured.Remove(captured);
            }
            Board.PutPiace(p, origin);

            // Short castling
            if (p is King && destination.y == origin.y + 2)
            {
                Piace rook = Board.RemovePiace(new Position(origin.x, origin.y + 1))!;
                rook.DecrementMoveCount();
                Board.PutPiace(rook, new Position(origin.x, origin.y + 3));
            }

            // Long castling
            if (p is King && destination.y == origin.y - 2)
            {
                Piace rook = Board.RemovePiace(new Position(origin.x, origin.y - 1))!;
                rook.DecrementMoveCount();
                Board.PutPiace(rook, new Position(origin.x, origin.y - 4));
            }

            // En passant: the captured pawn goes back beside the origin square
            int enPassantTargetLine = p.Color == Color.Write ? 2 : 5;
            if (p is Pawn && origin.y != destination.y && captured != null
                && captured == VulnerableEnPassant && destination.x == enPassantTargetLine)
            {
                Piace pawn = Board.RemovePiace(destination)!;
                Board.PutPiace(pawn, new Position(origin.x, destination.y));
            }
        }

        public void MakeMove(Position origin, Position destination)
        {
            Piace? captured = ExecuteMove(origin, destination);

            if (IsInCheck(CurrentPlayer))
            {
                UndoMove(origin, destination, captured);
                throw new chessboardException("Você não pode deixar seu rei em xeque!");
            }

            Piace p = Board.piace(destination)!;

            // Promotion: a pawn reaching the last line becomes a queen
            if (p is Pawn && ((p.Color == Color.Write && destination.x == 0) || (p.Color == Color.Black && destination.x == 7)))
            {
                Board.RemovePiace(destination);
                _pieces.Remove(p);
                Piace queen = new Queen(Board, p.Color);
                Board.PutPiace(queen, destination);
                _pieces.Add(queen);
            }

            // A pawn that just moved two squares can be captured en passant
            VulnerableEnPassant = (p is Pawn && Math.Abs(destination.x - origin.x) == 2) ? p : null;

            Color adversary = Adversary(CurrentPlayer);
            Check = IsInCheck(adversary);
            bool adversaryCanMove = HasLegalMove(adversary);

            if (!adversaryCanMove)
            {
                Finished = true;
                Checkmate = Check;
                Stalemate = !Check;
            }
            else
            {
                Turn++;
                CurrentPlayer = adversary;
            }
        }

        public void ValidateOrigin(Position position)
        {
            Board.positionValidation(position);
            Piace? p = Board.piace(position);
            if (p == null)
            {
                throw new chessboardException("Não existe peça na posição de origem escolhida!");
            }
            if (p.Color != CurrentPlayer)
            {
                throw new chessboardException("A peça de origem escolhida não é sua!");
            }
            if (!p.HasPossibleMoves())
            {
                throw new chessboardException("Não há movimentos possíveis para a peça de origem escolhida!");
            }
        }

        public void ValidateDestination(Position origin, Position destination)
        {
            Board.positionValidation(destination);
            if (!Board.piace(origin)!.CanMoveTo(destination))
            {
                throw new chessboardException("Posição de destino inválida!");
            }
        }

        private King? FindKing(Color color)
        {
            return PiecesInGame(color).OfType<King>().FirstOrDefault();
        }

        // True if any piece of the color "by" attacks the square.
        public bool IsSquareAttacked(Position square, Color by)
        {
            foreach (Piace p in PiecesInGame(by))
            {
                if (p is King)
                {
                    // Adjacency only (avoids infinite recursion through castling checks)
                    if (Math.Abs(p.Position.x - square.x) <= 1 && Math.Abs(p.Position.y - square.y) <= 1
                        && !(p.Position.x == square.x && p.Position.y == square.y))
                    {
                        return true;
                    }
                }
                else if (p is Pawn pawn)
                {
                    // Pawns only attack diagonally forward
                    if (square.x == p.Position.x + pawn.Direction && Math.Abs(square.y - p.Position.y) == 1)
                    {
                        return true;
                    }
                }
                else if (p.PossibleMovement()[square.x, square.y])
                {
                    return true;
                }
            }
            return false;
        }

        public bool IsInCheck(Color color)
        {
            King? king = FindKing(color);
            if (king == null)
            {
                throw new chessboardException($"Não existe rei da cor {color} no tabuleiro!");
            }
            return IsSquareAttacked(king.Position, Adversary(color));
        }

        // True if the color has at least one move that does not leave its own king in check.
        private bool HasLegalMove(Color color)
        {
            foreach (Piace p in PiecesInGame(color))
            {
                bool[,] mat = p.PossibleMovement();
                Position origin = new Position(p.Position.x, p.Position.y);
                for (int i = 0; i < Board.Lines; i++)
                {
                    for (int j = 0; j < Board.Columns; j++)
                    {
                        if (!mat[i, j])
                        {
                            continue;
                        }
                        Position destination = new Position(i, j);
                        Piace? captured = ExecuteMove(origin, destination);
                        bool stillInCheck = IsInCheck(color);
                        UndoMove(origin, destination, captured);
                        if (!stillInCheck)
                        {
                            return true;
                        }
                    }
                }
            }
            return false;
        }

        private void PutNewPiece(char column, int line, Piace piece)
        {
            Board.PutPiace(piece, new ChessPosition(column, line).ToPosition());
            _pieces.Add(piece);
        }

        private void PutPieces()
        {
            PutBackRank(Color.Write, 1);
            PutPawns(Color.Write, 2);
            PutBackRank(Color.Black, 8);
            PutPawns(Color.Black, 7);
        }

        private void PutBackRank(Color color, int line)
        {
            PutNewPiece('a', line, new Rook(Board, color));
            PutNewPiece('b', line, new Knight(Board, color));
            PutNewPiece('c', line, new Bishop(Board, color));
            PutNewPiece('d', line, new Queen(Board, color));
            PutNewPiece('e', line, new King(Board, color, this));
            PutNewPiece('f', line, new Bishop(Board, color));
            PutNewPiece('g', line, new Knight(Board, color));
            PutNewPiece('h', line, new Rook(Board, color));
        }

        private void PutPawns(Color color, int line)
        {
            for (char column = 'a'; column <= 'h'; column++)
            {
                PutNewPiece(column, line, new Pawn(Board, color, this));
            }
        }
    }
}
