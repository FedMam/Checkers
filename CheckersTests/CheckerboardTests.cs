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
        Assert.True(board.PlayerToMove == Player.White);
    }
    
    // Tests all cells of the English draughts (8x8) board.
    [Fact]
    public void BoardSetupTestB() {
        // English draughts board
        Checkerboard board = new Checkerboard(8, 3, Player.Black);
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
        Assert.True(board.PlayerToMove == Player.Black);
    }

    [Fact]
    public void FromStringTest() {
        string notation = "+O+@+/W+#+O/+@+O+/O+W+#/+W+#+";
        Checkerboard board = Checkerboard.FromString(5, notation, Player.White);
        for (int x = 0; x < 5; x++) {
            for (int y = 0; y < 5; y++)
                switch (notation[(4 - y) * 6 + x]) {
                    case '+': CellTest(board, x, y, Square.Empty); break;
                    case 'O': CellTest(board, x, y, Square.WhiteMan); break;
                    case 'W': CellTest(board, x, y, Square.WhiteKing); break;
                    case '@': CellTest(board, x, y, Square.BlackMan); break;
                    case '#': CellTest(board, x, y, Square.BlackKing); break;
                }
        }
    }

    [Fact]
    public void CrownTest() {
        Checkerboard board = Checkerboard.FromString(3, "O+@/+++/@+O", Player.White);
        board.Crown();
        CellTest(board, 0, 0, Square.BlackKing);
        CellTest(board, 0, 2, Square.WhiteKing);
        CellTest(board, 2, 0, Square.WhiteMan);
        CellTest(board, 2, 2, Square.BlackMan);
    }

    [Fact]
    public void ExecuteMoveTestA() {
        Checkerboard board = Checkerboard.FromString(5,"+++++/++#++/+++O+/+++++/+@+++", Player.Black);
        
        board.ExecuteMove(new Move(new Step(1, 0, 2, 1)));
        Assert.True(board.PlayerToMove == Player.White);
        CellTest(board, 1, 0, Square.Empty);
        CellTest(board, 2, 1, Square.BlackMan);
        
        board.ExecuteMove(new Move(new Step(3, 2, 1, 4, 2, 3)));
        Assert.True(board.PlayerToMove == Player.Black);
        CellTest(board, 3, 2, Square.Empty);
        CellTest(board, 1, 4, Square.WhiteKing);
        CellTest(board, 2, 3, Square.Empty);
    }

    [Fact]
    public void ExecuteMoveTestB() {
        Checkerboard board = Checkerboard.FromString(5,"+++++/" +
                                                       "+@+#+/" +
                                                       "+++++/" +
                                                       "+#+@+/" +
                                                       "++O++", Player.White);
        
        board.ExecuteMove(new Move(new Step[] {
            new Step(2, 0, 0, 2, 1, 1), 
            new Step(0, 2, 2, 4, 1, 3), 
            new Step(2, 4, 4, 2, 3, 3), 
            new Step(4, 2, 2, 0, 3, 1)
        }));
        
        CellTest(board, 1, 1, Square.Empty);
        CellTest(board, 3, 1, Square.Empty);
        CellTest(board, 1, 3, Square.Empty);
        CellTest(board, 3, 3, Square.Empty);
        
        // According to the rules of International checkers,
        // the black piece shouldn't have turned into a king
        // even though it has reached the last line during the move.
        // In Russian draughts, for example,
        // it would've turned into a king.
        CellTest(board, 2, 0, Square.WhiteMan);
    }

    [Fact]
    public void ExecuteStepTest() {
        Checkerboard board = Checkerboard.FromString(5, "+++++/+@+++/++O++/+++++/+++++", Player.Black);
        board.ExecuteStep(new Step(1, 3, 3, 1, 2, 2));
        Assert.False(board.PlayerToMove == Player.White);
        CellTest(board, 1, 3, Square.Empty);
        CellTest(board, 2, 2, Square.WhiteCaptured);
        CellTest(board, 3, 1, Square.BlackMan);
    }

    // "DrawMoves" means that players have made some king-only moves in a row
    // and if they continue like this, the game will be a draw.
    [Fact]
    public void DrawMovesTest() {
        Checkerboard board = Checkerboard.FromString(4, "+W++/++++/+O++/++#+", Player.White);
        for (int i = 0; i < 4; i++) {
            board.ExecuteMove(new Move(new Step(1, 3, 0, 2)));
            Assert.True(board.DrawMoves == 4 * i + 1);
            board.ExecuteMove(new Move(new Step(2, 0, 3, 1)));
            Assert.True(board.DrawMoves == 4 * i + 2);
            board.ExecuteMove(new Move(new Step(0, 2, 1, 3)));
            Assert.True(board.DrawMoves == 4 * i + 3);
            board.ExecuteMove(new Move(new Step(3, 1, 2, 0)));
            Assert.True(board.DrawMoves == 4 * i + 4);
        }

        board.ExecuteMove(new Move(new Step(1, 1, 2, 2)));
        Assert.True(board.DrawMoves == 0);

        for (int i = 0; i < 2; i++) {
            board.ExecuteMove(new Move(new Step(1, 3, 0, 2)));
            Assert.True(board.DrawMoves == 4 * i + 1);
            board.ExecuteMove(new Move(new Step(2, 0, 3, 1)));
            Assert.True(board.DrawMoves == 4 * i + 2);
            board.ExecuteMove(new Move(new Step(0, 2, 1, 3)));
            Assert.True(board.DrawMoves == 4 * i + 3);
            board.ExecuteMove(new Move(new Step(3, 1, 2, 0)));
            Assert.True(board.DrawMoves == 4 * i + 4);
        }
    }

    [Fact]
    public void RemoveCapturedPiecesTest() {
        Checkerboard board = Checkerboard.FromString(3, "XxX/xXx/XxX", Player.Black);
        board.RemoveCapturedPieces();
        for (int x = 0; x < 3; x++) {
            for (int y = 0; y < 3; y++) {
                CellTest(board, x, y, Square.Empty);
            }
        }
    }
}