using XadrezConsole.Chass;
using XadrezConsole.chess_board;
using XadrezConsole.chess_board.Exception;
namespace XadrezConsole
{
    internal class Program
    {
        static void Main(string[] args)
        {
            Console.OutputEncoding = System.Text.Encoding.UTF8;
            ChessMatch match = new ChessMatch();

            while (!match.Finished)
            {
                try
                {
                    Screen.Clear();
                    Screen.PrintMatch(match);

                    Console.WriteLine();
                    Console.Write("Origin: ");
                    Position origin = Screen.ReadChessPosition().ToPosition();
                    match.ValidateOrigin(origin);

                    bool[,] possibleMoves = match.Board.piace(origin)!.PossibleMovement();

                    Screen.Clear();
                    Screen.PrintChessBoard(match.Board, possibleMoves);

                    Console.WriteLine();
                    Console.Write("Destination: ");
                    Position destination = Screen.ReadChessPosition().ToPosition();
                    match.ValidateDestination(origin, destination);

                    match.MakeMove(origin, destination);
                }
                catch (chessboardException e)
                {
                    Console.WriteLine(e.Message);
                    Console.WriteLine("Press ENTER to continue...");
                    if (Console.ReadLine() == null)
                    {
                        return;
                    }
                }
            }

            Screen.Clear();
            Screen.PrintMatch(match);
        }
    }
}
