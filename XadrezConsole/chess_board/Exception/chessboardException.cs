using System;

namespace XadrezConsole.chess_board.Exception
{
    internal class chessboardException : IOException
    {
         public chessboardException(string message) : base(message)
        {
        }
    }
}
