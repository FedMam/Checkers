using static Checkers.GameMechanics;

namespace CheckersTests;

public class GetAllMovesTests {
    [Fact]
    public void StandardMovesTestA() {
        Checkerboard board = new Checkerboard(8, 3);
        Move[] moves = GetAllMoves(board);
        
        Assert.True(moves.Length == 7);
        Assert.Contains(new Move(new Step(2, 2, 3, 3)), moves);
        Assert.Contains(new Move(new Step(6, 2, 5, 3)), moves);
        
        board.ExecuteMove(new Move(new Step(6, 2, 5, 3)));
        moves = GetAllMoves(board);
        Assert.Contains(new Move(new Step(1, 5, 2, 4)), moves);
        Assert.Contains(new Move(new Step(5, 5, 4, 4)), moves);
    }

    [Fact]
    public void StandardMovesTestB() {
        Checkerboard board = Checkerboard.FromString(3, "@+@/+O+/+++", Player.White);
        Assert.True(GetAllMoves(board).Length == 0);
    }

    [Fact]
    public void KingMovesTest() {
        Checkerboard board = Checkerboard.FromString(5, "+++++/+++++/++W++/+++++/++++#", Player.White);
        Move[] moves = GetAllMoves(board);
        Assert.True(moves.Length == 7);
        Assert.Contains(new Move(new Step(2, 2, 1, 3)), moves);
        Assert.Contains(new Move(new Step(2, 2, 3, 1)), moves);
    }

    [Fact]
    public void CanIgnoreCaptureTest() {
        Checkerboard board = Checkerboard.FromString(8, 
            "++++++++/+@+@+@+@/++++++++/+@+@+@+@/" +
            "++++++++/+@+++@+@/++O+++++/++++++++", Player.Black);
        Move[] moves = GetAllMoves(board);
        Assert.True(moves.Length == 1);
        Assert.Contains(new Move(new Step(1, 2, 3, 0, 2, 1)), moves);
    }

    [Fact]
    public void ShouldCaptureTheMostTest() {
        Checkerboard board = Checkerboard.FromString(8,
            "++++++++/" +
            "++@+++@+/" +
            "+++++O++/" +
            "++@+++@+/" +
            "++++++++/" +
            "++@+@+++/" +
            "+O+O+O++/" +
            "++++++++", Player.White);
        Move[] moves = GetAllMoves(board);
        foreach (Move move in moves) {
            Assert.True(move.StepCount == 3);
        }
    }

    [Fact]
    public void CaptureFindingTestA() {
        Checkerboard checkerboard = Checkerboard.FromString(5, "O++++/+@+@+/+++++/+@+@+/+++++", Player.White);
        Move[] moves = GetAllMoves(checkerboard);
        foreach (Move move in moves) {
            Assert.True(move.StepCount == 2);
        }
    }

    [Fact]
    public void CaptureFindingTestB() {
        Checkerboard checkerboard = Checkerboard.FromString(8,
            "+O++++++/" +
            "++@+++@+/" +
            "++++++++/" +
            "++@+++@+/" +
            "++++++++/" +
            "++@+@+++/" +
            "++++++++/" +
            "++++++++", Player.White);
        Move[] moves = GetAllMoves(checkerboard);
        Assert.True(moves.Length > 0);
        Assert.True(moves[0].StepCount == 6);
    }

    [Fact]
    public void CaptureFindingTestC() {
        Checkerboard checkerboard = Checkerboard.FromString(10,
        "#+++++++++/" +
        "+++++W++++/" +
        "++++++++++/" +
        "+++O++++++/" +
        "++++++++++/" +
        "++++++++++/" +
        "++++O+++++/" +
        "+++++++O++/" +
        "++++O+++++/" +
        "++++++++++", Player.Black);
        Move[] moves = GetAllMoves(checkerboard);
        Assert.True(moves.Length == 1);
        Assert.True(moves[0].StepCount == 5);
    }

    // Again, in Russian draughts it would be possible to capture
    // all enemy pieces, hovewer in International checkers it's not possible.
    [Fact]
    public void SpecialRuleTest() {
        Checkerboard checkerboard = Checkerboard.FromString(10,
            "++++++++++/" +
            "++@+@+++++/" +
            "++++++++++/" +
            "++@+++++++/" +
            "++++++++++/" +
            "++@+++++@+/" +
            "+O++++++++/" +
            "++++++++++/" +
            "+++++++@++/" +
            "++++++++++", Player.White);
        Move[] moves = GetAllMoves(checkerboard);
        Assert.True(moves.Length == 1);
        Assert.True(moves[0].StepCount == 4);
    }
}