using System;
using System.Collections.Generic;
using CellPos = System.Tuple<int, int>; // position on the board

namespace Checkers; 

// Note:
// In the documentation, "man" means a standard piece ⛀ ⛂,
// and "king" (or "damka") means a piece which can move multiple cells at once ⛁ ⛃.

// IMPORTANT!!!
// The game uses International Checkers rules:
// https://ru.wikipedia.org/wiki/%D0%9C%D0%B5%D0%B6%D0%B4%D1%83%D0%BD%D0%B0%D1%80%D0%BE%D0%B4%D0%BD%D1%8B%D0%B5_%D1%88%D0%B0%D1%88%D0%BA%D0%B8#%D0%9F%D1%80%D0%B0%D0%B2%D0%B8%D0%BB%D0%B0_%D0%B8%D0%B3%D1%80%D1%8B
// (in Russian)
// For example, when a piece captures and reaches the last line but can
// continue capturing as a man, it doesn't turn into a king and continues
// as a man.
// It only turns into a king if it has landed onto the last line
// after finishing its move.

/// <summary>
/// This class is used to calculate all possible moves from a position
/// and to determine if a player wins.
/// </summary>
public static class GameMechanics {

    // Determines whether the coordinates are greater than or equal to 0
    // and less than the size of the board.
    // This helps to avoid IndexOutOfRangeException.
    private static bool Correct(Checkerboard board, int x, int y) {
        return x >= 0 && y >= 0 && x < board.Size && y < board.Size;
    }

    // Determines whether the two squares have uncaptured pieces
    // of opposite colors. This can tell us if one can capture
    // another or not.
    private static bool AreEnemies(Square a, Square b) {
        // If piece A is an uncaptured piece (man or king)...
        if (Math.Abs((int)a) == 1 || Math.Abs((int)a) == 2)
            // If piece B is an uncaptured piece...
            if (Math.Abs((int)b) == 1 || Math.Abs((int)b) == 2)
                // If the pieces are of opposite colors...
                if ((int)a > 0 != (int)b > 0)
                    return true;
        return false;
    }

    // Returns all possible moves from a position.
    public static Move[] GetAllMoves(Checkerboard board) {
        List<Move> moves = new List<Move>();

        for (int x = 0; x < board.Size; x++) {
            for (int y = 0; y < board.Size; y++) {
                // If the piece is a man of the player who is to move...
                if (board[x, y] == (board.PlayerToMove ==
                                    Player.White
                        ? Square.WhiteMan
                        : Square.BlackMan)) {
                    // Try to find captures first...
                    if (!GetAllCaptures(board, x, y, new List<Step>(), ref moves)) {
                        // ...and if we haven't found any, find all standard moves
                        
                        // Standard move (one square diagonally)
                        // dir: the direction for the move
                        // (men of different colours move in different directions)
                        int dir = board.PlayerToMove == Player.White ? 1 : -1;
                        if (Correct(board, x - 1, y + dir) && board[x - 1, y + dir] == Square.Empty)
                            moves.Add(new Move(new Step(x, y, x - 1, y + dir)));
                        if (Correct(board, x + 1, y + dir) && board[x + 1, y + dir] == Square.Empty)
                            moves.Add(new Move(new Step(x, y, x + 1, y + dir)));
                    }
                }
                // If it is a king of that player...
                if (board[x, y] == (board.PlayerToMove ==
                                    Player.White
                        ? Square.WhiteKing
                        : Square.BlackKing)) {
                    // Try to find captures first...
                    if (!GetAllCaptures(board, x, y, new List<Step>(), ref moves)) {
                        // ...and if we haven't found any, find all standard moves
                        
                        // Standard move (without capturing)
                        // dirX and dirY: directions (left or right, away from White or away from Black)
                        // Example: dirX = 1, dirY = -1: right-down diagonally
                        foreach (int dirX in new [] { 1, -1 }) {
                            foreach (int dirY in new [] { 1, -1 }) {
                                // d = distance (from start point).
                                // We are now checking every cell that the king
                                // can reach by moving diagonally
                                // in 4 directions, defined by dirX and dirY.
                                int d = 1;
                                while (Correct(board, x + d * dirX, y + d * dirY) &&
                                       board[x + d * dirX, y + d * dirY] == Square.Empty) {
                                    moves.Add(new Move(new Step(x, y, 
                                        x + d * dirX, y + d * dirY)));
                                    d++;
                                }
                            }
                        }
                    }
                }
            }
        }

        // We should capture as many pieces as we can.
        // Thus, moves that capture less than maximum
        // number of enemy pieces are forbidden.
        int maxCaptures = 0;
        foreach (Move move in moves) {
            if (move.StepCount > maxCaptures)
                // If the move is a capture, not a standard move...
                if (move[0].CaptureX != -1 && move[0].CaptureY != -1)
                    maxCaptures = move.StepCount;
        }
        // maxCaptures == 0 means that no captures are available.
        if (maxCaptures == 0) return moves.ToArray();
        
        // Filter the moves so that only the longest captures are left.
        List<Move> longestMoves = new List<Move>();
        foreach (Move move in moves) {
            if (move.StepCount == maxCaptures)
                // If the move is a capture, not a standard move...
                if (move[0].CaptureX != -1 && move[0].CaptureY != -1)
                    longestMoves.Add(move);
        }
        return longestMoves.ToArray();
    }

    // This recursive function returns all capture moves that a piece
    // standing at [x, y] can make.
    // prevSteps: all the captures (steps) the piece has already done.
    // Returns false if the piece cannot capture anything.
    private static bool GetAllCaptures(Checkerboard board, int x, int y,
        List<Step> prevSteps, ref List<Move> moves) {
        bool isKing = Math.Abs((int)board[x, y]) == 2;
        bool canContinue = false;
        
        if (!isKing) {
            // dirX and dirY define one of the four directions we check.
            foreach (int dirX in new [] { 1, -1 }) {
                foreach (int dirY in new [] { 1, -1 }) {
                    if (!Correct(board, x + dirX, y + dirY))
                        continue;
                    if (!Correct(board, x + 2 * dirX, y + 2 * dirY)) 
                        continue;
                    
                    // If the piece in the cell one square away from
                    // the moving piece is not an uncaptured piece of the
                    // opposite color (enemy piece)...
                    if (!AreEnemies(board[x + dirX, y + dirY], board[x, y]))
                        continue;
                    // If the cell 2 squares away (diagonally)
                    // from the moving piece is not empty...
                    if (board[x + 2 * dirX, y + 2 * dirY] != Square.Empty)
                        continue;
                    
                    canContinue = true;
                    
                    // Call the function recursively
                    // to calculate all the captures from
                    // where the piece will be after
                    // making the capture we've found.
                    Checkerboard boardAfterCapture = board.Copy();
                    Step newStep = new Step(x, y,
                        x + 2 * dirX, y + 2 * dirY, x + dirX, y + dirY);
                    boardAfterCapture.ExecuteStep(newStep);
                    List<Step> steps = prevSteps.GetRange(0, prevSteps.Count);
                    steps.Add(newStep);

                    GetAllCaptures(boardAfterCapture, x + 2 * dirX, y + 2 * dirY,
                        steps, ref moves);
                }
            }
        }
        else {
            foreach (int dirX in new[] { 1, -1 }) {
                foreach (int dirY in new[] { 1, -1 }) {
                    // Move into a direction.
                    // If we have found an enemy piece,
                    // we continue moving.
                    // If we've found an empty cell further
                    // than the enemy piece,
                    // it means we've found a possible capture.
                    // d: distance
                    int d = 1;
                    while (Correct(board, x + d * dirX, y + d * dirY) &&
                           board[x + d * dirX, y + d * dirY] == Square.Empty)
                        d++;
                    // If the cell we stopped at (it's not empty)
                    // has an enemy piece that hasn't been captured yet...
                    if (Correct(board, x + d * dirX, y + d * dirY) &&
                        AreEnemies(board[x + d * dirX, y + d * dirY], board[x, y]) &&
                        Math.Abs((int)board[x + d * dirX, y + d * dirY]) < 3) {
                        // ...then move further while we find empty cells.
                        int dep = d; // dep = distance from [x, y] to the enemy piece
                        d++;
                        while (Correct(board, x + d * dirX, y + d * dirY) &&
                               board[x + d * dirX, y + d * dirY] == Square.Empty) {
                            canContinue = true;
                    
                            // Call the function recursively
                            // to calculate all the captures from
                            // where the piece will be after
                            // making the capture we've found.
                            Checkerboard boardAfterCapture = board.Copy();
                            Step newStep = new Step(x, y,
                                x + d * dirX, y + d * dirY,
                                x + dep * dirX, y + dep * dirY);
                            boardAfterCapture.ExecuteStep(newStep);
                            List<Step> steps = prevSteps.GetRange(0, prevSteps.Count);
                            steps.Add(newStep);

                            GetAllCaptures(boardAfterCapture, x + d * dirX, y + d * dirY,
                                steps, ref moves);
                            d++;
                        }
                    }
                }
            }
        }
        // If we cannot continue capturing,
        // it means we have found all captures a long capture consists of.
        if (!canContinue && prevSteps.Count > 0) {
            moves.Add(new Move(prevSteps.ToArray()));
        }

        return canContinue;
    }

    public static GameState GetGameState(Checkerboard board) {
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
        if (whiteMenCount + whiteKingsCount == 0) return GameState.BlackWon;
        if (blackMenCount + blackKingsCount == 0) return GameState.WhiteWon;

        // 25 king-only moves
        if (board.DrawMoves >= 25) return GameState.Draw;
        
        // Two kings only
        if (whiteMenCount == 0 && blackMenCount == 0 &&
            whiteKingsCount == 1 && blackKingsCount == 1)
            return GameState.Draw;
        
        // There are more complicated rules
        // that determine if the game is a draw,
        // but maybe they won't be implemented there.

        return GameState.InProcess;
    }
}

public enum GameState {
    InProcess = 0,
    WhiteWon = 1,
    BlackWon = 2,
    Draw = -1
}