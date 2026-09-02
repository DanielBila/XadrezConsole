using XadrezConsole.chess_board;
using XadrezConsole.chess_board.Enum; 
namespace XadrezConsole.Chass
{
    internal class King : Piace
    {


        public King(ChessBoard chassboard, Color color)
            : base(chassboard, color)
        {
        }
        private bool CanMove(Position position)
        {
            Piace p = ChessBoard.piace(position);
            return p == null || p.Color != Color;
        }

        public override bool[,] PossibleMovement()
        {
            bool[,] mat = new bool[ChessBoard.Lines, ChessBoard.Columns];
            
            Position position = new Position(0, 0);

            // North
            position.SetValues(position.x - 1, position.y);
            if (ChessBoard.validation(position) && CanMove(position))
            {
                mat[position.x, position.y] = true;
            }
            // North East
            position.SetValues(position.x - 1, position.y + 1);
            if (ChessBoard.validation(position) && CanMove(position))
            {
                mat[position.x, position.y] = true;
            }
            // East
            position.SetValues(position.x, position.y + 1);
            if (ChessBoard.validation(position) && CanMove(position))
            {
                mat[position.x, position.y] = true;
            }
            // South East
            position.SetValues(position.x + 1, position.y + 1);
            if (ChessBoard.validation(position) && CanMove(position))
            {
                mat[position.x, position.y] = true;
            }
            // South
            position.SetValues(position.x + 1, position.y);
            if (ChessBoard.validation(position) && CanMove(position))
            {
                mat[position.x, position.y] = true;
            }
            // South West
            position.SetValues(position.x + 1, position.y - 1);
            if (ChessBoard.validation(position) && CanMove(position))
            {
                mat[position.x, position.y] = true;
            }
            // West
            position.SetValues(position.x, position.y - 1);
            if (ChessBoard.validation(position) && CanMove(position))
            {
                mat[position.x, position.y] = true;
            }
            // North West
            position.SetValues(position.x - 1, position.y - 1);
            if (ChessBoard.validation(position) && CanMove(position))
            {
                mat[position.x, position.y] = true;
            }          
            return mat;
        }

        override public string ToString()
        {
            return "K";
        }
    }
}
