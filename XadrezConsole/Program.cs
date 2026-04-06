using XadrezConsole.Chass;
using XadrezConsole.chess_board;

namespace XadrezConsole
{
    internal class Program
    {
        static void Main(string[] args)
        {
            ChessBoard chessBoard = new ChessBoard(8, 8);
            chessBoard.PutPiace(new King(chessBoard, chess_board.Enum.Color.Black), new Position(0, 0));
            chessBoard.PutPiace(new Rook(chessBoard,chess_board.Enum.Color.Black), new Position(5,0));
            PrintChessBoard(chessBoard);

        }


        // Function to print the chessboard.
        public static void PrintChessBoard(ChessBoard chessBoard)
        {
            for (int i = 0; i < chessBoard.Lines; i++)
            {
                for (int j = 0; j < chessBoard.Columns; j++)
                {
                    if (chessBoard.Piaces[i, j] == null)
                    {
                        Console.Write("- ");
                    }
                    else
                    {
                        Console.Write(chessBoard.Piaces[i, j] + " ");
                    }
                }
                Console.WriteLine();
            }
        }
    }
}
