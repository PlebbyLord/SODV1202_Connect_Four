namespace ConnectFour
{
    public abstract class Player
    {
        public string Name { get; set; }
        public char Disc { get; set; }

        public Player(string name, char disc)
        {
            Name = name;
            Disc = disc;
        }

        public abstract int GetMove(Board board);
    }
}