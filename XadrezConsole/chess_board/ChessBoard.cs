using XadrezConsole.chess_board.Exception;

namespace XadrezConsole.chess_board
{
    internal class ChessBoard
    {
        public int Lines { get; set; }
        public int Columns { get; set; }
        public Piace?[,] Piaces { get; set; }

        public ChessBoard(int lines, int columns)
        {
            Lines = lines;
            Columns = columns;
            Piaces = new Piace?[Lines, Columns];
        }

        public Piace? piace(Position position)
        {
            return Piaces[position.x, position.y];
        }

        public Piace? piace(int x, int y)
        {
            return Piaces[x, y];
        }

        public void PutPiace(Piace piace, Position position)
        {
            if (exitPiace(position))
            {
                throw new chessboardException("There is already a piece in this position.");
            }
            piace.Position = position;
            Piaces[position.x, position.y] = piace;
        }

        public Piace? RemovePiace(Position position)
        {
            Piace? aux = piace(position);
            if (aux == null)
            {
                return null;
            }
            aux.Position = null!;
            Piaces[position.x, position.y] = null;
            return aux;
        }

        public bool exitPiace(Position position)
        {
            positionValidation(position);
            return piace(position) != null;
        }

        public bool validation(Position position)
        {
            if (position.x < 0 || position.x >= Lines || position.y < 0 || position.y >= Columns)
            {
                return false;
            }
            return true;
        }

        public void positionValidation(Position position)
        {
            if (validation(position) == false)
            {
                throw new chessboardException("Invalid position.");
            }
        }
    }
}
