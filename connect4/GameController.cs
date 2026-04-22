namespace ConnectFour
{
    public class GameController
    {
        private Board board;
        private Player player1;
        private Player player2;
        private View view;

        public GameController(Player p1, Player p2)
        {
            board = new Board();
            player1 = p1;
            player2 = p2;
            view = new View();
        }

        public void StartGame()
        {
            Player current = player1;
            view.DisplayBoard(board);

            while (true)
            {
                int col = current.GetMove(board);
                board.DropDisc(col, current.Disc);
                view.DisplayBoard(board);

                if (board.CheckWin(current.Disc))
                {
                    view.DisplayWinner(current.Name);
                    break;
                }

                if (board.IsFull())
                {
                    view.DisplayDraw();
                    break;
                }

                current = (current == player1) ? player2 : player1;
            }

            view.AskPlayAgain();
        }
    }
}