namespace ConnectFour;

public class GameState
{
    static GameState()
    {
        CalculateWinningPlaces();
    }

    /// <summary>
    /// Indicates whether a player has won, the game is a tie, or the game is ongoing
    /// </summary>
    public enum WinState
    {
        No_Winner = 0,
        Player1_Wins = 1,
        Player2_Wins = 2,
        Tie = 3
    }

    /// <summary>
    /// The player whose turn it is (Player 1 starts)
    /// </summary>
    public int PlayerTurn => TheBoard.Count(x => x != 0) % 2 + 1;

    /// <summary>
    /// Number of pieces currently on the board
    /// </summary>
    public int CurrentTurn => TheBoard.Count(x => x != 0);

    public static readonly List<int[]> WinningPlaces = new();

    public static void CalculateWinningPlaces()
    {
        // Horizontal
        for (byte row = 0; row < 6; row++)
        {
            byte start = (byte)(row * 7);
            for (byte col = start; col <= start + 3; col++)
            {
                WinningPlaces.Add(new int[]
                {
                    col,
                    col + 1,
                    col + 2,
                    col + 3
                });
            }
        }

        // Vertical
        for (byte col = 0; col < 7; col++)
        {
            for (byte row = 0; row <= 14; row += 7)
            {
                WinningPlaces.Add(new int[]
                {
                    col + row,
                    col + row + 7,
                    col + row + 14,
                    col + row + 21
                });
            }
        }

        // Diagonal "/"
        for (byte col = 0; col < 4; col++)
        {
            for (byte row = 21; row <= 35; row += 7)
            {
                WinningPlaces.Add(new int[]
                {
                    row + col,
                    row + col - 6,
                    row + col - 12,
                    row + col - 18
                });
            }
        }

        // Diagonal "\"
        for (byte col = 0; col < 4; col++)
        {
            for (byte row = 0; row <= 14; row += 7)
            {
                WinningPlaces.Add(new int[]
                {
                    row + col,
                    row + col + 8,
                    row + col + 16,
                    row + col + 24
                });
            }
        }
    }

    /// <summary>
    /// Evaluates the board and returns the current win state
    /// </summary>
    public WinState CheckForWin()
    {
        if (CurrentTurn < 7)
            return WinState.No_Winner;

        foreach (var scenario in WinningPlaces)
        {
            int value = TheBoard[scenario[0]];
            if (value == 0) continue;

            if (TheBoard[scenario[1]] == value &&
                TheBoard[scenario[2]] == value &&
                TheBoard[scenario[3]] == value)
            {
                return (WinState)value;
            }
        }

        return CurrentTurn == 42 ? WinState.Tie : WinState.No_Winner;
    }

    /// <summary>
    /// Drops a piece into the specified column
    /// </summary>
    public byte PlayPiece(int column)
    {
        if (CurrentWinState != WinState.No_Winner)
            throw new ArgumentException("Game is over");

        if (column < 0 || column > 6)
            throw new ArgumentException("Invalid column");

        if (TheBoard[column] != 0)
            throw new ArgumentException("Column is full");

        int landingSpot = column;

        while (landingSpot + 7 < 42 && TheBoard[landingSpot + 7] == 0)
        {
            landingSpot += 7;
        }

        TheBoard[landingSpot] = PlayerTurn;

        return ConvertLandingSpotToRow(landingSpot);
    }

    public List<int> TheBoard { get; private set; } = new(new int[42]);

    public void ResetBoard()
    {
        TheBoard = new List<int>(new int[42]);
    }

    private byte ConvertLandingSpotToRow(int landingSpot)
    {
        return (byte)(landingSpot / 7 + 1);
    }

 
    /// <summary>
    /// Public access to current win state
    /// </summary>
    public WinState CurrentWinState => CheckForWin();
}
