namespace CheckersTests; 

public class OtherTests {
    [Fact]
    public void MoveEqualityTest() {
        // ReSharper disable once EqualExpressionComparison
        Assert.True(Equals(new Move(new Step[] {
            new Step(1, 1, 3, 3, 2, 2),
            new Step(3, 3, 5, 1, 4, 2),
            new Step(5, 1, 7, 3, 6, 2),
        } ), new Move(new Step[] {
            new Step(1, 1, 3, 3, 2, 2),
            new Step(3, 3, 5, 1, 4, 2),
            new Step(5, 1, 7, 3, 6, 2),
        } )));
    }
}