namespace ConnectFour
{
    public class View
    {
        public void DisplayBoard(Board board)
        {
            Console.Clear();
            Console.WriteLine("\n  1   2   3   4   5   6   7");
            Console.WriteLine(" +---+---+---+---+---+---+---+");

            for (int r = 0; r < Board.Rows; r++)
            {
                Console.Write(" |");
                for (int c = 0; c < Board.Cols; c++)
                {
                    char cell = board.GetCell(r, c);
                    if (cell == 'R')
                    {
                        Console.ForegroundColor = ConsoleColor.Red;
                        Console.Write($" {cell} ");
                        Console.ResetColor();
                    }
                    else if (cell == 'Y')
                    {
                        Console.ForegroundColor = ConsoleColor.Yellow;
                        Console.Write($" {cell} ");
                        Console.ResetColor();
                    }
                    else
                    {
                        Console.Write($" {cell} ");
                    }
                    Console.Write("|");
                }
                Console.WriteLine();
                Console.WriteLine(" +---+---+---+---+---+---+---+");
            }
            Console.WriteLine();
        }

        public void DisplayWinner(string name)
        {
            Console.ForegroundColor = ConsoleColor.Green;
            Console.WriteLine($"🎉 {name} wins! Congratulations!");
            Console.ResetColor();
        }

        public void DisplayDraw()
        {
            Console.ForegroundColor = ConsoleColor.Cyan;
            Console.WriteLine("It's a draw! Well played both!");
            Console.ResetColor();
        }

        public void AskPlayAgain()
        {
            Console.WriteLine("\nThanks for playing Connect Four!");
        }
    }
}