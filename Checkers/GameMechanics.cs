using CellPos = System.Tuple<int, int>; // position on the board

namespace Checkers; 

// Note:
// In the documentation, "man" means a standard piece ⛀ ⛂,
// and "king" (or "damka") means a piece which has reached the last line ⛁ ⛃.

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
public static partial class GameMechanics {

    // Determines whether the coordinates are greater than or equal to 0
    // and less than the size of the board.
    // This helps to avoid IndexOutOfRangeException.
    public static bool Correct(Checkerboard board, int x, int y) {
        return x >= 0 && y >= 0 && x < board.Size && y < board.Size;
    }

    // Determines whether the two squares have uncaptured pieces
    // of opposite colors. This can tell us if one can capture
    // another or not.
    public static bool AreEnemies(Square a, Square b) {
        // If piece A is an uncaptured piece (man or king)...
        if (IsMan(a) || IsKing(a))
            // If piece B is an uncaptured piece...
            if (IsMan(b) || IsKing(b))
                // If the pieces are of opposite colors...
                if ((int)a > 0 != (int)b > 0)
                    return true;
        return false;
    }
    
    // Does the same as AreEnemies, but returns true is the pieces
    // are of the same color.
    public static bool AreAllies(Square a, Square b) {
        // If piece A is an uncaptured piece (man or king)...
        if (IsMan(a) || IsKing(a))
            // If piece B is an uncaptured piece...
            if (IsMan(b) || IsKing(b))
                // If the pieces are of the same colors...
                if ((int)a > 0 == (int)b > 0)
                    return true;
        return false;
    }

    public static bool IsMan(Square sq) => sq == Square.WhiteMan || sq == Square.BlackMan;
    public static bool IsKing(Square sq) => sq == Square.WhiteKing || sq == Square.BlackKing;

    // Determines which player a piece belongs to.
    public static Player? Side(Square sq) {
        switch (sq) {
            case Square.WhiteMan:
            case Square.WhiteKing:
                return Player.White;
            case Square.BlackMan:
            case Square.BlackKing:
                return Player.Black;
            default:
                return null;
        }
    }

    // Note: This function does not determine game state if both players have pieces left,
    // but one of them doesn't have moves left.
    public static GameState DetermineGameState(Checkerboard board) {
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
        if (whiteMenCount + whiteKingsCount == 0)
            return GameState.BlackWon;
        if (blackMenCount + blackKingsCount == 0)
            return GameState.WhiteWon;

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