using System;
using System.Collections.Generic;
using EvaluatedMoves = System.Tuple<Checkers.Move[], float[]>; // evaluated move

namespace Checkers; 

public partial class CheckersAI {
    // These functions, the main functions
    // of a checkers AI, are put into a separate file
    // because they're just too large.
    // The AI is using the minimax algorithm and
    // Alpha-Beta pruning algorithm (by default White is the maximizer)
    
    // Tutorials used:
    // https://www.geeksforgeeks.org/minimax-algorithm-in-game-theory-set-1-introduction/
    // https://www.javatpoint.com/ai-alpha-beta-pruning

    // This prevents memory leak.
    private List<Checkerboard> boardStack = new List<Checkerboard>();
    private List<Move[]> movesStack = new List<Move[]>();

    // This function gets an evaluation for all moves
    // and chooses one of them (maybe not the very best one).
    public Move ChooseBestMove(Checkerboard board) {
        Move[] moves = GameMechanics.GetAllMoves(board);
        float[] marks = new float[moves.Length];

        for (int i = 0; i < moves.Length; i++) {
            boardStack.Clear();
            boardStack.Add(board.Copy());
            boardStack[0].ExecuteMove(moves[i]);
            movesStack.Clear();
            
            marks[i] = Minimax(0, 0, -200000000, 200000000, board.PlayerToMove);
        }

        // Choose the best mark of a move.
        // "best" = highest for White and lowest for Black.
        float bestMark = marks[0];
        for (int i = 1; i < moves.Length; i++) {
            if (board.PlayerToMove == Player.White)
                bestMark = Math.Max(marks[i], bestMark);
            else bestMark = Math.Min(marks[i], bestMark);
        }
        
        // DEBUG
        // Console.WriteLine(bestMark);
        //
        
        // Choose all moves that are not worse
        // than bestMark - Accuracy.
        List<Move> bestMoves = new List<Move>();
        for (int i = 0; i < moves.Length; i++) {
            if (Math.Abs(bestMark - marks[i]) <= Accuracy) {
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

    private float Minimax(int d, int boardNum, float alpha, float beta, Player aISide) {
        if (boardNum >= movesStack.Count)
            movesStack.Add(GameMechanics.GetAllMoves(boardStack[boardNum]));
        else movesStack[boardNum] = GameMechanics.GetAllMoves(boardStack[boardNum]);
        
        if (movesStack[boardNum].Length == 0) { // If there are no moves from this position...
            return boardStack[boardNum].PlayerToMove == Player.White ? -100000000 : 100000000;
        }

        // If we have already reached the maximum depth...
        if (d >= Depth) return Evaluate(boardStack[boardNum], aISide);

        float bestMark = boardStack[boardNum].PlayerToMove == Player.White ? -100000000 : 100000000;

        for (int i = 0; i < movesStack[boardNum].Length; i++) {
            if (movesStack[boardNum][i].StepCount == 0) continue;

            if (boardNum + 1 >= boardStack.Count) {
                boardStack.Add(boardStack[boardNum].Copy());
            }
            else boardStack[boardNum + 1].CopyPosition(boardStack[boardNum]);
            
            boardStack[boardNum + 1].ExecuteMove(movesStack[boardNum][i]);

            int nextMoveDepth;
            if (!CalculateCombinations) nextMoveDepth = d + 1;
            else {
                if (movesStack[boardNum][i][0].CaptureX != -1 && movesStack[boardNum][i][0].CaptureY != -1) // If the move is a capture...
                    nextMoveDepth = d;
                if (movesStack[boardNum].Length == 1) // If the move is a forced move...
                    nextMoveDepth = d;
                else nextMoveDepth = d + 1;
            }

            float nextMoveMark = Minimax(nextMoveDepth, boardNum + 1, alpha, beta, aISide);

            // White wants to maximize the evaluation,
            // while Black tries to minimize it.
            if (boardStack[boardNum].PlayerToMove == Player.White) {
                bestMark = Math.Max(bestMark, nextMoveMark);
                alpha = Math.Max(bestMark, alpha);
            }
            else {
                bestMark = Math.Min(bestMark, nextMoveMark);
                beta = Math.Min(bestMark, beta);
            }

            if (alpha >= beta) break;
        }

        return bestMark;
    }
}