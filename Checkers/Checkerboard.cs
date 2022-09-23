using System;
using System.Buffers.Binary;
using System.Collections.Generic;
using CellPos = System.Tuple<int, int>; // position on the board

namespace Checkers;

/// <summary>
/// Class describing the game position (board, pieces on it, which player to move and so on).
/// </summary>
public class Checkerboard {
    public int Size { get; init; } // board: Size x Size (10 for international checkers,
                                  // 8 for English and Russian draughts).

    private Square[,] board; // that's where the board will be stored.
    
    // Number of king-only moves in a row (when it reaches 25, the game is a draw).
    public int DrawMoves { get; set; }

    // rowsFill: how many rows to fill with Checkers pieces
    // (4 for international checkers, 3 for English/Russian draughts).
    public Checkerboard(int size, int rowsFill) {
        Size = size;
        board = new Square[size, size];
        DrawMoves = 0;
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
    }
    
    // Private constructor that creates an instance of the board
    // from another board.
    // Used only for method Copy().
    public Checkerboard(int size, Square[,] _board, int drawMoves) {
        Size = size;
        DrawMoves = 0;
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

    public List<Tuple<CellPos, Square>> RemoveCapturedPieces() {
        List<Tuple<CellPos, Square>> capturedPieces = new List<Tuple<CellPos, Square>>();
        for (int x = 0; x < Size; x++) {
            for (int y = 0; y < Size; y++) {
                // If the piece standing on [x, y] was captured...
                if (board[x, y] == Square.BlackCaptured || board[x, y] == Square.WhiteCaptured) {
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

    public Checkerboard Copy() => new Checkerboard(Size, board, DrawMoves);

    public void ExecuteStep(Step step) {
        board[step.FinishX, step.FinishY] = board[step.StartX, step.StartY];
        board[step.StartX, step.StartY] = Square.Empty;
        if (step.CaptureX != -1 && step.CaptureY != -1)
            board[step.CaptureX, step.CaptureY] = board[step.CaptureX, step.CaptureY] > 0?
                    Square.WhiteCaptured : Square.BlackCaptured;
    }

    // This is used for the AI
    public void ExecuteMove(Move move) {
        if (move.StepCount == 0) return;
        for (int i = 0; i < move.StepCount; i++) {
            ExecuteStep(move[i]);
        }
        // Crowning
        Crown();
        
        /* Step lastStep = move[move.StepCount - 1];
        if (board[lastStep.FinishX, lastStep.FinishY] == Square.WhiteMan)
            if (lastStep.FinishY == Size - 1)
                board[lastStep.FinishX, lastStep.FinishY] = Square.WhiteKing;
        
        if (board[lastStep.FinishX, lastStep.FinishY] == Square.BlackMan)
            if (lastStep.FinishY == 0)
                board[lastStep.FinishX, lastStep.FinishY] = Square.BlackKing; */

        RemoveCapturedPieces();
    }

    // Crown the pieces which landed onto the last line (turn them into kings)
    public void Crown() {
        for (int x = 0; x < Size; x++) {
            if (board[x, Size - 1] == Square.WhiteMan)
                board[x, Size - 1] = Square.WhiteKing;
            if (board[x, 0] == Square.BlackMan)
                board[x, 0] = Square.BlackKing;
        }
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