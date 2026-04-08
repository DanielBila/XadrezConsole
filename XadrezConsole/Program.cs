using XadrezConsole.Chass;
using XadrezConsole.chess_board;
using XadrezConsole.chess_board.Enum;
using XadrezConsole.chess_board.Exception;
namespace XadrezConsole
{
    internal class Program
    {
        static void Main(string[] args)
        {
            try
            {
                ChessBoard chessBoard = new ChessBoard(8, 8);
                chessBoard.PutPiace(new Rook(chessBoard, Color.Write), new Position(0, 0));
                chessBoard.PutPiace(new Rook(chessBoard, Color.Black), new Position(2, 4));


                PrintChessBoard(chessBoard);
            }
            catch (chessboardException m)
            {
                Console.WriteLine(m.Message);
            }

        }


        // Function to print the chessboard.
        public static void PrintChessBoard(ChessBoard chessBoard)
        {
            for (int i = 0; i < chessBoard.Lines; i++)
            {
                Console.Write($"{8 - i} ");
                for (int j = 0; j < chessBoard.Columns; j++)
                {
                    
                    if (chessBoard.Piaces[i, j] == null)
                    {
                        Console.Write("- ");
                    }
                    else
                    {
                        PrintPiace(chessBoard.Piaces[i,j]);
                        Console.Write(" ");
                    }
                }
                Console.WriteLine("");
            }
            Console.WriteLine("  a b c d e f g h");
        }
        
        public static void PrintPiace(Piace piace)
        {
            if(piace.Color == Color.Write)
            {
                Console.Write(piace);
            }else
            {
                ConsoleColor aux = Console.ForegroundColor;
                Console.ForegroundColor = ConsoleColor.Yellow;
                Console.Write(piace);
                Console.ForegroundColor = aux;
            }





        }
    }
}
