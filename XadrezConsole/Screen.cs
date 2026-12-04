using XadrezConsole.Chass;
using XadrezConsole.chess_board;
using XadrezConsole.chess_board.Enum;
using XadrezConsole.chess_board.Exception;
namespace XadrezConsole
{
    internal static class Screen
    {
        public static void Clear()
        {
            try
            {
                Console.Clear();
            }
            catch (IOException)
            {
                // Output redirected (no real console): just skip clearing.
            }
        }

        public static void PrintMatch(ChessMatch match)
        {
            PrintChessBoard(match.Board);
            Console.WriteLine();
            PrintCapturedPieces(match);
            Console.WriteLine();
            Console.WriteLine($"Turno: {match.Turn}");

            if (!match.Finished)
            {
                Console.WriteLine($"Aguardando jogada: {ColorName(match.CurrentPlayer)}");
                if (match.Check)
                {
                    Console.WriteLine("XEQUE!");
                }
            }
            else if (match.Checkmate)
            {
                Console.WriteLine("XEQUE-MATE!");
                Console.WriteLine($"Vencedor: {ColorName(match.CurrentPlayer)}");
            }
            else if (match.Stalemate)
            {
                Console.WriteLine("Afogamento (stalemate)! A partida terminou empatada.");
            }
        }

        public static string ColorName(Color color)
        {
            return color == Color.Write ? "Brancas" : "Pretas";
        }

        private static void PrintCapturedPieces(ChessMatch match)
        {
            Console.WriteLine("Peças capturadas:");
            Console.Write("Brancas: ");
            PrintSet(match.CapturedPieces(Color.Write));
            Console.Write("Pretas:  ");
            ConsoleColor aux = Console.ForegroundColor;
            Console.ForegroundColor = ConsoleColor.Yellow;
            PrintSet(match.CapturedPieces(Color.Black));
            Console.ForegroundColor = aux;
        }

        private static void PrintSet(HashSet<Piace> set)
        {
            Console.WriteLine("[" + string.Join(" ", set) + "]");
        }

        // Function to print the chessboard.
        public static void PrintChessBoard(ChessBoard chessBoard)
        {
            PrintChessBoard(chessBoard, new bool[chessBoard.Lines, chessBoard.Columns]);
        }

        // Prints the chessboard highlighting the possible moves.
        public static void PrintChessBoard(ChessBoard chessBoard, bool[,] possibleMoves)
        {
            ConsoleColor originalBackground = Console.BackgroundColor;
            ConsoleColor highlight = ConsoleColor.DarkGray;

            for (int i = 0; i < chessBoard.Lines; i++)
            {
                Console.Write($"{8 - i} ");
                for (int j = 0; j < chessBoard.Columns; j++)
                {
                    Console.BackgroundColor = possibleMoves[i, j] ? highlight : originalBackground;
                    PrintPiace(chessBoard.piace(i, j));
                    Console.BackgroundColor = originalBackground;
                    Console.Write(" ");
                }
                Console.WriteLine();
            }
            Console.WriteLine("  a b c d e f g h");
            Console.BackgroundColor = originalBackground;
        }

        public static void PrintPiace(Piace? piace)
        {
            if (piace == null)
            {
                Console.Write("-");
            }
            else if (piace.Color == Color.Write)
            {
                Console.Write(piace);
            }
            else
            {
                ConsoleColor aux = Console.ForegroundColor;
                Console.ForegroundColor = ConsoleColor.Yellow;
                Console.Write(piace);
                Console.ForegroundColor = aux;
            }
        }

        // Reads a position like "e2" typed by the user.
        public static ChessPosition ReadChessPosition()
        {
            string? input = Console.ReadLine();
            if (input == null)
            {
                // End of input (e.g. Ctrl+Z / closed stream): leave the game.
                Console.WriteLine();
                Environment.Exit(0);
            }
            input = input.Trim().ToLower();
            if (input.Length != 2 || input[0] < 'a' || input[0] > 'h' || input[1] < '1' || input[1] > '8')
            {
                throw new chessboardException("Posição inválida! Use o formato coluna+linha, ex: e2");
            }
            return new ChessPosition(input[0], input[1] - '0');
        }
    }
}
