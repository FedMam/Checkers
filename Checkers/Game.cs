using System;
using System.Collections.Generic;
using CellPos = System.Tuple<int, int>; // position on the board

namespace Checkers; 

/// <summary>
/// This class describes a game between the two players.
/// </summary>
public class Game {
    private Checkerboard board;
    public Checkerboard Board { get => board; }
    
    public Player PlayerToMove { get; set; }
    
    // GameState is defined in GameMechanics.cs
    public GameState GameState { get; set; }
    
    // Number of king-only moves in a row (when it reaches 25, the game is a draw).
    public int DrawMoves { get; set; }
    
    // A list of points where the piece landed during last move.
    // This is used for the output.
    private List<CellPos> lastMovePoints;
    public List<CellPos> LastMovePoints => lastMovePoints;

    public event EventHandler<EventArgs> OnGameFinished; 

    public Game(Checkerboard board, Player playerToMove = Player.White) {
        this.board = board;
        PlayerToMove = playerToMove;
        GameState = GameState.InProcess;
        DrawMoves = 0;
        lastMovePoints = new List<CellPos>();
        OnGameFinished = (sender, args) => { };
    }
    
    public void ExecuteStep(Step step) {
        board.ExecuteStep(step);
        lastMovePoints.Add(new CellPos(step.StartX, step.StartY));
    }

    public void ClearMovePoints() => lastMovePoints.Clear();

    // Only needed for console output.
    public void ExecuteMove(Move move) {
        for (int i = 0; i < move.StepCount; i++) {
            ExecuteStep(move[i]);
        }
    }

    public Move[] GetAllMoves() {
        Move[] moves = GameMechanics.GetAllMoves(board, PlayerToMove);
        if (moves.Length == 0) {
            // Stalemate (the player cannot move and thus loses the game)
            GameState = PlayerToMove == Player.White ? GameState.BlackWon : GameState.WhiteWon;
            OnGameFinished(this, EventArgs.Empty);
        }
        return moves;
    }

    public void NextMove() {
        // Crown the pieces which landed onto the last line (turn them into kings)
        for (int x = 0; x < board.Size; x++) {
            if (board[x, board.Size - 1] == Square.WhiteMan)
                board[x, board.Size - 1] = Square.WhiteKing;
            if (board[x, 0] == Square.BlackMan)
                board[x, 0] = Square.BlackKing;
        }
        DetermineGameState();
        PlayerToMove = PlayerToMove == Player.White ? Player.Black : Player.White;
        board.RemoveCapturedPieces();
    } 

    private void DetermineGameState() {
        int whiteMenCount = 0, whiteKingsCount = 0;
        int blackMenCount = 0, blackKingsCount = 0;
        for (int x = 0; x < board.Size; x++) {
            for (int y = 0; y < board.Size; y++) {
                switch (board[x, y]) {
                    case Square.WhiteMan:
                        whiteMenCount++;
                        break;
                    case Square.BlackMan:
                        blackMenCount++;
                        break;
                    case Square.WhiteKing:
                        whiteKingsCount++;
                        break;
                    case Square.BlackKing:
                        blackKingsCount++;
                        break;
                }
            }
        }
        
        // One player has no pieces left
        if (whiteMenCount + whiteKingsCount == 0) {
            GameState = GameState.BlackWon;
            OnGameFinished(this, new EventArgs());
            return;
        }
        if (blackMenCount + blackKingsCount == 0) {
            GameState = GameState.WhiteWon;
            OnGameFinished(this, new EventArgs());
            return;
        }

        // 25 king-only moves
        if (DrawMoves >= 25) {
            GameState = GameState.Draw;
            OnGameFinished(this, new EventArgs());
            return;
        }
        
        // Two kings only
        if (whiteMenCount == 0 && blackMenCount == 0 &&
            whiteKingsCount == 1 && blackKingsCount == 1) {
            GameState = GameState.Draw;
            OnGameFinished(this, new EventArgs());
            return;
        }

        // There are more complicated rules
        // that determine if the game is a draw,
        // but maybe they won't be implemented there.

        GameState = GameState.InProcess;
    }
}