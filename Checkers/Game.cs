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

    public Player PlayerToMove {
        get => board.PlayerToMove;
        set => board.PlayerToMove = value;
    }
    
    // GameState is defined in GameMechanics.cs
    public GameState GameState { get; set; }

    // A list of points where the piece landed during last move.
    // This is used for the output.
    private List<CellPos> lastMovePoints;
    public List<CellPos> LastMovePoints => lastMovePoints;

    public Game(Checkerboard board) {
        this.board = board;
        PlayerToMove = board.PlayerToMove;
        GameState = GameState.InProcess;
        lastMovePoints = new List<CellPos>();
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
        NextMove();
    }

    public Move[] GetAllMoves() {
        Move[] moves = GameMechanics.GetAllMoves(board);
        if (moves.Length == 0) {
            // Stalemate (the player cannot move and thus loses the game)
            GameState = PlayerToMove == Player.White ? GameState.BlackWon : GameState.WhiteWon;
        }
        return moves;
    }

    // Execute only after all steps
    public void NextMove() {
        board.Crown();
        DetermineGameState();
        PlayerToMove = PlayerToMove == Player.White ? Player.Black : Player.White;
        board.RemoveCapturedPieces();
    }

    public void DetermineGameState() {
        GameState = GameMechanics.DetermineGameState(board);
    }
}