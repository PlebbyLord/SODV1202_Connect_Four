namespace ConnectFour
{
    public class ComputerPlayer : Player
    {
        private Random random = new Random();

        public ComputerPlayer(string name, char disc) : base(name, disc) { }

        public override int GetMove(Board board)
        {
            Console.WriteLine($"{Name} is thinking...");

            // 1. Try to win
            int winning = FindBestMove(board, Disc);
            if (winning != -1) return winning;

            // 2. Block opponent from winning
            char opponentDisc = Disc == 'R' ? 'Y' : 'R';
            int blocking = FindBestMove(board, opponentDisc);
            if (blocking != -1) return blocking;

            // 3. Prefer center column
            if (!board.IsColumnFull(3)) return 3;

            // 4. Pick a random valid column
            List<int> validCols = new List<int>();
            for (int c = 0; c < Board.Cols; c++)
                if (!board.IsColumnFull(c))
                    validCols.Add(c);

            return validCols[random.Next(validCols.Count)];
        }

        private int FindBestMove(Board board, char disc)
        {
            for (int c = 0; c < Board.Cols; c++)
            {
                if (board.IsColumnFull(c)) continue;

                Board copy = board.Clone();
                copy.DropDisc(c, disc);
                if (copy.CheckWin(disc))
                    return c;
            }
            return -1;
        }
    }
}