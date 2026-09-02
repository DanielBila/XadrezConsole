namespace XadrezConsole.chess_board
{
    internal class Position
    {
        public int x { get; set; }
        public int y { get; set; }

        public Position(int x, int y)
        {
            this.x = x;
            this.y = y;
        }

        public void SetValues(int x, int y)
        {
            this.x = x;
            this.y = y;
        }


        override public string ToString()
        {
            return $"{x},{y}";
        }
    }
}
