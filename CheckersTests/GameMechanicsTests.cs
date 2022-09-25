namespace CheckersTests; 

public class GameMechanicsTests {
    [Fact]
    public void CorrectTest() {
        Checkerboard board = new Checkerboard(5, 2);
        Assert.True(GameMechanics.Correct(board, 0, 0));
        Assert.True(GameMechanics.Correct(board, 2, 3));
        Assert.True(GameMechanics.Correct(board, 4, 4));
        Assert.False(GameMechanics.Correct(board, -1, 0));
        Assert.False(GameMechanics.Correct(board, 5, 4));
        Assert.False(GameMechanics.Correct(board, 3, 5));
        Assert.False(GameMechanics.Correct(board, 0, 6));
        Assert.False(GameMechanics.Correct(board, -2, -2));
    }

    [Fact]
    public void HelperFunctionsTest() {
        Assert.True(GameMechanics.IsMan(Square.WhiteMan));
        Assert.True(GameMechanics.IsKing(Square.BlackKing));
        Assert.True(GameMechanics.AreEnemies(Square.WhiteMan, Square.BlackKing));
        Assert.True(GameMechanics.AreAllies(Square.WhiteKing, Square.WhiteMan));
        Assert.True(GameMechanics.Side(Square.BlackKing) == Player.Black);
        
        Assert.False(GameMechanics.IsMan(Square.WhiteKing));
        Assert.False(GameMechanics.IsKing(Square.Empty));
        Assert.False(GameMechanics.AreEnemies(Square.BlackMan, Square.BlackKing));
        Assert.False(GameMechanics.AreAllies(Square.WhiteKing, Square.WhiteCaptured));
        Assert.False(GameMechanics.Side(Square.WhiteCaptured) == Player.White);
    }

    [Fact]
    public void DetermineGameStateTest() {
        Checkerboard board = Checkerboard.FromString(5, "+++++/+O+O+/++O++/+W+W+/+++++", Player.White);
        Assert.True(GameMechanics.DetermineGameState(board) == GameState.WhiteWon);
        
        board = Checkerboard.FromString(5, "+++++/+++++/+++++/+W+#+/+++++", Player.White);
        Assert.True(GameMechanics.DetermineGameState(board) == GameState.Draw);
        
        board = Checkerboard.FromString(4, "+W++/++++/+O++/++#+", Player.White);
        Assert.True(GameMechanics.DetermineGameState(board) == GameState.InProcess);
        for (int i = 0; i < 14; i++) {
            board.ExecuteMove(new Move(new Step(1, 3, 0, 2)));
            Assert.True(board.DrawMoves == 4 * i + 1);
            board.ExecuteMove(new Move(new Step(2, 0, 3, 1)));
            Assert.True(board.DrawMoves == 4 * i + 2);
            board.ExecuteMove(new Move(new Step(0, 2, 1, 3)));
            Assert.True(board.DrawMoves == 4 * i + 3);
            board.ExecuteMove(new Move(new Step(3, 1, 2, 0)));
            Assert.True(board.DrawMoves == 4 * i + 4);
        }
        Assert.True(GameMechanics.DetermineGameState(board) == GameState.Draw);
    }
}