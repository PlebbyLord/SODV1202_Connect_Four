namespace ConnectFour
{
    public class HumanPlayer : Player
    {
        public HumanPlayer(string name, char disc) : base(name, disc) { }

        public override int GetMove(Board board)
        {
            while (true)
            {
                Console.Write($"{Name}, enter column (1-7): ");
                string input = Console.ReadLine();

                if (int.TryParse(input, out int col))
                {
                    col--; // Convert to 0-indexed
                    if (col >= 0 && col < Board.Cols && !board.IsColumnFull(col))
                        return col;
                    else
                        Console.WriteLine("Invalid move. Column is full or out of range.");
                }
                else
                {
                    Console.WriteLine("Please enter a number between 1 and 7.");
                }
            }
        }
    }
}