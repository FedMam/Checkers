using Xunit;
using Checkers;

namespace CheckersTests; 

public class CheckerboardTests {
    private void CellTest(Checkerboard board, int x, int y, Square expected) {
        // This method tests a single cell (square) of the board
        Assert.True(board[x, y] == expected,
            String.Format("Board test failed: {0} should be" +
                          " at X = {1}, Y = {2}, but {3} was found", expected,
                x, y, board[x, y]));
    }
    
    // Picks cells from the International checkers board on setup and compares them
    // with what they should be.
    [Fact]
    public void BoardSetupTestA() {
        // International Checkers board
        Checkerboard board = new Checkerboard(10, 4);
        CellTest(board, 0, 2, Square.WhiteMan);
        CellTest(board, 9, 1, Square.WhiteMan);
        CellTest(board, 3, 9, Square.BlackMan);
        CellTest(board, 2, 3, Square.Empty);
        CellTest(board, 7, 5, Square.Empty);
        CellTest(board, 6, 8, Square.BlackMan);
        CellTest(board, 9, 9, Square.BlackMan);
        CellTest(board, 0, 9, Square.Empty);
        CellTest(board, 4, 4, Square.Empty);
    }
    
    // Tests all cells of the English draughts (8x8) board.
    [Fact]
    public void BoardSetupTestB() {
        // English draughts board
        Checkerboard board = new Checkerboard(8, 3);
        for (int y = 0; y < 8; y++) {
            for (int x = 0; x < 8; x++) {
                Square shouldBe = Square.Empty;
                if ((x + y) % 2 == 0) {
                    if (y < 3) shouldBe = Square.WhiteMan;
                    if (y > 4) shouldBe = Square.BlackMan;
                }
                CellTest(board, x, y, shouldBe);
            }
        }
    }
}