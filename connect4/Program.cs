namespace ConnectFour
{
    class Program
    {
        static void Main(string[] args)
        {
            Console.WriteLine("=== Welcome to Connect Four ===\n");
            Console.WriteLine("Select game mode:");
            Console.WriteLine("1. Player vs Player");
            Console.WriteLine("2. Player vs Computer");
            Console.Write("\nEnter choice (1 or 2): ");

            string choice = Console.ReadLine();

            Player player1 = new HumanPlayer("Player 1 (R)", 'R');
            Player player2;

            if (choice == "2")
            {
                player2 = new ComputerPlayer("Computer (Y)", 'Y');
            }
            else
            {
                player2 = new HumanPlayer("Player 2 (Y)", 'Y');
            }

            bool playAgain = true;
            while (playAgain)
            {
                GameController game = new GameController(player1, player2);
                game.StartGame();

                Console.Write("\nPlay again? (y/n): ");
                string again = Console.ReadLine();
                playAgain = again?.ToLower() == "y";
            }

            Console.WriteLine("\nGoodbye! 👋");
        }
    }
}