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

    private Square[,] board; // that's where the board will be stored.
    
    public Player PlayerToMove { get; set; }
    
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
    private Checkerboard(int size, Player playerToMove, Square[,] position, int drawMoves) {
        Size = size;
        DrawMoves = 0;
        PlayerToMove = playerToMove;
        this.board = new Square[size, size];
        for (int x = 0; x < size; x++)
        for (int y = 0; y < size; y++)
            this.board[x, y] = position[x, y];
    }
    
    // This is used only for testing.
    // Input format:
    // ++O+ O - white man
    // +W++ @ - black man
    // ++@+ W - white king
    // +#++ # - black king
    // + - empty square; '/' after each line
    // Note that the last line for White is first in the string.
    // Example input (4x4 board): "++O+/+W++/++@+/+#++", where ++O+ is the last line
    // (kings row) for White.

    public Checkerboard FromString(int size, String position, Player playerToMove, int drawMoves = 0) {
        Checkerboard board = new Checkerboard(size, playerToMove,
            new Square[size, size], drawMoves);
        String[] lines = position.Split("/");
        for (int y = size - 1; y >= 0; y--) {
            for (int x = 0; x < size; x++) {
                switch (lines[size - 1 - y][x]) {
                    case '+': board[x, y] = Square.Empty; break;
                    case 'O': board[x, y] = Square.WhiteMan; break;
                    case '@': board[x, y] = Square.BlackMan; break;
                    case 'W': board[x, y] = Square.WhiteKing; break;
                    case '#': board[x, y] = Square.BlackKing; break;
                }
            }
        }
        return board;
    }

    // Copy the position from another board.
    // Its size should be equal to to that of the board we're copying to.
    public bool CopyPosition(Checkerboard anotherBoard) {
        if (anotherBoard.Size != Size) return false;
        PlayerToMove = anotherBoard.PlayerToMove;
        DrawMoves = anotherBoard.DrawMoves;
        for (int x = 0; x < Size; x++) {
            for (int y = 0; y < Size; y++) {
                board[x, y] = anotherBoard[x, y];
            }
        }
        return true;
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

    public Checkerboard Copy() => new Checkerboard(Size, PlayerToMove, board, DrawMoves);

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
        if (GameMechanics.IsKing(board[move[0].StartX, move[0].StartY]) &&
            move[0].CaptureX == -1 && move[0].CaptureY == -1)
            DrawMoves++;
        for (int i = 0; i < move.StepCount; i++) {
            ExecuteStep(move[i]);
        }
        // Crowning
        Crown();
        // Change the player who is to make the next move
        PlayerToMove = PlayerToMove == Player.White ? Player.Black : Player.White;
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
/// Enum describing a checkerboard square (possibly with a ⛀ ⛃ Checkers piece ⛁ ⛂).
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