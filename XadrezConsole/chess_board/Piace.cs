using XadrezConsole.chess_board.Enum;

namespace XadrezConsole.chess_board
{
    internal class Piace
    {
        public Position Position { get; set; }
        public Color Color { get; set; }
        public int MoveCount { get; set; }
        public ChessBoard ChessBoard { get; set; }

        public Piace( ChessBoard chessBoard, Color color)
        {
            Position = null;
            Color = color;
            MoveCount = 0;
            ChessBoard = chessBoard;
        }
    }
}
