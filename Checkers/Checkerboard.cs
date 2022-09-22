using System;
using System.Collections.Generic;
using CellPos = System.Tuple<int, int>; // position on the board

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
        // Set up the board.
        // We fill the first [rowsFill] rows from White's side with white pieces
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
        // Set other properties
        PlayerToMove = Player.White;
        GameState = GameState.InProcess;
        DrawMoves = 0;
        lastMovePoints = new List<CellPos>();
    }
    
    // Private constructor that creates an instance of the board
    // and allows to manually set all its parameters rather than
    // setting up the board automatically.
    // Used only for method Copy().
    private Checkerboard(int size, Square[,] _board, Player playerToMove, GameState state, 
        int drawMoves, List<CellPos> lMP) {
        Size = size;
        PlayerToMove = playerToMove;
        GameState = state;
        DrawMoves = drawMoves;
        lastMovePoints = new List<CellPos>();
        lastMovePoints.AddRange(lMP);
        
        this.board = new Square[size, size];
        for (int x = 0; x < size; x++)
        for (int y = 0; y < size; y++)
            this.board[x, y] = _board[x, y];
    }

    // X = 0 is the leftmost (from White's view) column.
    // X = 1 is the rightmost (from White's view) column.
    // Y = 0 is the row that is closest to White.
    // Y = Size - 1 is the row that is closest to Black.
    public Square this[int x, int y] {
        get => board[x, y];
        set => board[x, y] = value;
    }
    
    // A list of points where the piece landed during last move.
    // This is used for the output.
    private List<CellPos> lastMovePoints;
    public List<CellPos> LastMovePoints => lastMovePoints;

    public List<Tuple<CellPos, Square>> RemoveCapturedPieces() {
        List<Tuple<CellPos, Square>> capturedPieces = new List<Tuple<CellPos, Square>>();
        for (int x = 0; x < Size; x++) {
            for (int y = 0; y < Size; y++) {
                // If the piece standing on [x, y] was captured...
                if (Math.Abs((int)board[x, y]) == 3) {
                    // ...add it and its position to the list and remove it from the board
                    capturedPieces.Add(new Tuple<CellPos, Square>(new CellPos(x, y),
                        board[x, y]));
                    board[x, y] = Square.Empty;
                }
            }
        }
        // Returning the list of all captured & removed pieces
        // may be needed for the output.
        return capturedPieces;
    } 
    
    public void NextMove() {
        PlayerToMove = PlayerToMove == Player.White ? Player.Black : Player.White;
        lastMovePoints.Clear();
    }

    public Checkerboard Copy() => new Checkerboard(Size, board, PlayerToMove,
        GameState, DrawMoves, lastMovePoints);

    public void ExecuteStep(Step step) {
        board[step.FinishX, step.FinishY] = board[step.StartX, step.StartY];
        board[step.StartX, step.StartY] = Square.Empty;
        if (step.CaptureX != -1 && step.CaptureY != -1)
            board[step.CaptureX, step.CaptureY] = board[step.CaptureX, step.CaptureY] > 0?
                    Square.WhiteCaptured : Square.BlackCaptured;
        lastMovePoints.Add(new CellPos(step.StartX, step.StartY));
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
    BlackKing = -2,
    WhiteCaptured = 3, // a piece that has been captured, but hasn't been removed from the board
    BlackCaptured = 4  // capturing pieces may not jump over these again ("turkish blow" rule: https://ru.wikipedia.org/wiki/%D0%A2%D1%83%D1%80%D0%B5%D1%86%D0%BA%D0%B8%D0%B9_%D1%83%D0%B4%D0%B0%D1%80).
}

public enum Player {
    White = 1,
    Black = 2
}