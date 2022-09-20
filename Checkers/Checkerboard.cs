namespace Checkers;

/// <summary>
/// Class describing the game position (board, pieces on it, which player to move and so on).
/// </summary>
public class Checkerboard {
    public int Size { get; init; } // board: Size x Size (10 for international checkers,
                                  // 8 for English and Russian draughts).
    public Player PlayerToMove { get; set; }
    // GameState is defined in GameMechanics.cs
    public GameState GameState { get; set; }
    // Number of king-only moves in a row (when it reaches 25, the game is a draw).
    public int DrawMoves { get; set; }

    private Square[,] board; // that's where the board will be stored.

    // rowsFill: how many rows to fill with Checkers pieces
    // (4 for international checkers, 3 for English/Russian draughts).
    public Checkerboard(int size, int rowsFill) {
        Size = size;
        board = new Square[size, size];
        // Fill the first [rowsFill] rows from White's side with white pieces
        // and from Black's side with black pieces.
        for (int y = 0; y < size; y++) {
            for (int x = 0; x < size; x++) {
                if (y < rowsFill && (x + y) % 2 == 0)
                    // Put a white piece
                    board[x, y] = Square.WhiteMan;
                else if (size - 1 - y < rowsFill && (x + y) % 2 == 0)
                    // Put a black piece
                    board[x, y] = Square.BlackMan;
                else board[x, y] = Square.Empty;
            }
        }
    }

    // X = 0 is the leftmost (from White's view) column.
    // X = 1 is the rightmost (from White's view) column.
    // Y = 0 is the row that is closest to White.
    // Y = Size - 1 is the row that is closest to Black.
    public Square this[int x, int y] => board[x, y];

    public void ExecuteStep(Step step) {
        board[step.FinishX, step.FinishY] = board[step.StartX, step.StartY];
        board[step.StartX, step.StartY] = Square.Empty;
        if (step.CaptureX != -1 && step.CaptureY != -1)
            board[step.CaptureX, step.CaptureY] = Square.Empty;
    }
}

/// <summary>
/// Struct describing a checkerboard square (possibly with a ⛀ ⛃ Checkers piece ⛁ ⛂).
/// </summary>
public enum Square {
    Empty = 0,
    WhiteMan = 1,
    WhiteKing = 2,
    BlackMan = -1,
    BlackKing = -2
}

public enum Player {
    White = 1,
    Black = 2
}