using ConnectFour;

namespace ConnectFour
{
	public class Board
	{
		public const int Rows = 6;
		public const int Cols = 7;
		public char[,] grid;

        public Board Clone()
        {
            Board copy = new Board();
            for (int r = 0; r < Rows; r++)
                for (int c = 0; c < Cols; c++)
                    copy.grid[r, c] = this.grid[r, c];
            return copy;
        }

        public Board()
		{
			grid = new char[Rows, Cols];
			InitializeBoard();
		}

		private void InitializeBoard()
		{
			for (int r = 0; r < Rows; r++)
				for (int c = 0; c < Cols; c++)
					grid[r, c] = '.';
		}

		public char GetCell(int row, int col) => grid[row, col];

		public bool IsColumnFull(int col) => grid[0, col] != '.';

		public bool DropDisc(int col, char disc)
		{
			if (col < 0 || col >= Cols || IsColumnFull(col))
				return false;

			for (int r = Rows - 1; r >= 0; r--)
			{
				if (grid[r, col] == '.')
				{
					grid[r, col] = disc;
					return true;
				}
			}
			return false;
		}

		public bool CheckWin(char disc)
		{
			// Horizontal
			for (int r = 0; r < Rows; r++)
				for (int c = 0; c <= Cols - 4; c++)
					if (grid[r, c] == disc && grid[r, c + 1] == disc &&
						grid[r, c + 2] == disc && grid[r, c + 3] == disc)
						return true;

			// Vertical
			for (int r = 0; r <= Rows - 4; r++)
				for (int c = 0; c < Cols; c++)
					if (grid[r, c] == disc && grid[r + 1, c] == disc &&
						grid[r + 2, c] == disc && grid[r + 3, c] == disc)
						return true;

			// Diagonal down-right
			for (int r = 0; r <= Rows - 4; r++)
				for (int c = 0; c <= Cols - 4; c++)
					if (grid[r, c] == disc && grid[r + 1, c + 1] == disc &&
						grid[r + 2, c + 2] == disc && grid[r + 3, c + 3] == disc)
						return true;

			// Diagonal down-left
			for (int r = 0; r <= Rows - 4; r++)
				for (int c = 3; c < Cols; c++)
					if (grid[r, c] == disc && grid[r + 1, c - 1] == disc &&
						grid[r + 2, c - 2] == disc && grid[r + 3, c - 3] == disc)
						return true;

			return false;
		}

		public bool IsFull()
		{
			for (int c = 0; c < Cols; c++)
				if (!IsColumnFull(c)) return false;
			return true;
		}

		public void Reset() => InitializeBoard();
	}
}

