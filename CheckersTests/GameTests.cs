namespace CheckersTests; 

public class GameTests {
    private void CellTest(Game game, int x, int y, Square expected) {
        // This method tests a single cell (square) of the board
        Assert.True(game.Board[x, y] == expected,
            String.Format("Board test failed: {0} should be" +
                          " at X = {1}, Y = {2}, but {3} was found", expected,
                x, y, game.Board[x, y]));
    }

    [Fact]
    public void ExecuteMoveTest() {
        Game game = new Game(Checkerboard.FromString(5, "+++++/++#++/+++O+/+++++/+@+++", Player.Black));
        
        game.ExecuteMove(new Move(new Step(1, 0, 2, 1)));
        Assert.True(game.PlayerToMove == Player.White);
        
        game.ExecuteMove(new Move(new Step(3, 2, 1, 4, 2, 3)));
        Assert.True(game.PlayerToMove == Player.Black);
        CellTest(game, 3, 2, Square.Empty);
        CellTest(game, 1, 4, Square.WhiteKing);
        CellTest(game, 2, 3, Square.Empty);
    }
    
    [Fact]
    public void NextMoveTest() {
        Move move = new Move(new Step[] {
            new Step(0, 0, 2, 2, 1, 1),
            new Step(2, 2, 4, 4, 3, 3)
        });
        Checkerboard board = Checkerboard.FromString(5, "+++++/+++@+/+++++/+@+++/O++++", Player.White);
        Game game = new Game(Checkerboard.FromString(5, "+++++/+++@+/+++++/+@+++/O++++", Player.White));
        
        board.ExecuteMove(move);
        
        game.ExecuteStep(move[0]);
        game.ExecuteStep(move[1]);
        game.NextMove();

        for (int x = 0; x < 5; x++) {
            for (int y = 0; y < 5; y++) {
                Assert.True(board[x, y] == game.Board[x, y]);
            }
        }
    }

    [Fact]
    public void LastMovePointsTest() {
        Game game = new Game(Checkerboard.FromString(5,"+++++/" +
                                                       "+@+#+/" +
                                                       "+++++/" +
                                                       "+#+@+/" +
                                                       "++O++", Player.White));
        
        game.ExecuteMove(new Move(new Step[] {
            new Step(2, 0, 0, 2, 1, 1), 
            new Step(0, 2, 2, 4, 1, 3), 
            new Step(2, 4, 4, 2, 3, 3), 
            new Step(4, 2, 2, 0, 3, 1)
        }));
        Assert.Contains(new Tuple<int, int>(0, 2), game.LastMovePoints);
        Assert.Contains(new Tuple<int, int>(2, 0), game.LastMovePoints);
        Assert.Contains(new Tuple<int, int>(2, 4), game.LastMovePoints);
        Assert.Contains(new Tuple<int, int>(4, 2), game.LastMovePoints);
    }
}