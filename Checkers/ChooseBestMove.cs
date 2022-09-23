using System;
using System.Collections.Generic;
using EvaluatedMoves = System.Tuple<Checkers.Move[], float[]>; // evaluated move

namespace Checkers; 

public partial class CheckersAI {
    // These functions, the main functions
    // of a checkers AI, are put into a separate file
    // because they're just too large.
    // The AI is using the minimax algorithm.
    
    // This function gets an evaluation for all moves
    // and chooses one of them (maybe not the very best one).
    public Move ChooseBestMove(Checkerboard board, Player playerToMove) {
        Move[] moves = GameMechanics.GetAllMoves(board, playerToMove);
        float[] marks = Minimax(0, board, playerToMove, moves);
        
        // Choose the best mark of a move.
        float bestMark = marks[0];
        for (int i = 1; i < moves.Length; i++) {
            if (marks[i] > bestMark) {
                bestMark = marks[i];
            }
        }
        
        // DEBUG
        Console.WriteLine(bestMark);
        //
        
        // Choose all moves that are not worse
        // than bestMark - Accuracy.
        List<Move> bestMoves = new List<Move>();
        for (int i = 0; i < moves.Length; i++) {
            if (bestMark - marks[i] <= Accuracy) {
                bestMoves.Add(moves[i]);
            }
        }

        // Then choose a random move out of these.
        // This prevents the program from being strictly deterministic.
        // The less Accuracy is, the more powerful the AI should be.
        Random rand = new Random();
        int bestMoveId = rand.Next(bestMoves.Count);
        
        return bestMoves[bestMoveId];
    }

    private float[] Minimax(int d, Checkerboard board, Player playerToMove) {
        Move[] moves = GameMechanics.GetAllMoves(board, playerToMove);
        return Minimax(d, board, playerToMove, moves);
    }
    
    private float[] Minimax(int d, Checkerboard board, Player playerToMove, Move[] moves) {
        float[] marks = new float[moves.Length];

        if (moves.Length == 0) { // If there are no moves from this position...
            return new float[] { -100000000 };
        }

        for (int i = 0; i < moves.Length; i++) {
            if (moves[i].StepCount == 0) {
                marks[i] = -200000000;
                continue;
            }
            
            Checkerboard boardAfterMove = board.Copy();
            boardAfterMove.ExecuteMove(moves[i]);
            Player opponent = playerToMove == Player.White ? Player.Black : Player.White;
            
            // If we have already reached the maximum depth...
            if (d == Depth) {
                marks[i] = -Evaluate(boardAfterMove, opponent);
                // DEBUG
                // Console.WriteLine(marks[i]);
                //
            }
            else {
                int nextMoveDepth;
                if (!CalculateCombinations) nextMoveDepth = d + 1;
                else {
                    if (moves[i][0].CaptureX != -1 && moves[i][0].CaptureY != -1) // If the move is a capture...
                        nextMoveDepth = d;
                    if (moves.Length == 1) // If the move is a forced move...
                        nextMoveDepth = d;
                    else nextMoveDepth = d + 1;
                }
                
                float[] nextMoveMarks = Minimax(nextMoveDepth, boardAfterMove, opponent);

                // Why -mark?
                // Because the better a move is for our opponent,
                // the worse it is for us.
                marks[i] = -nextMoveMarks[0];
                foreach (float mark in nextMoveMarks)
                    marks[i] = Math.Max(marks[i], -mark);
            }
        }

        return marks;
    }
}