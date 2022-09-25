using Xunit.Abstractions;
using Xunit.Sdk;

namespace CheckersTests; 

public class CheckersAITest {
    // The most powerful AI that the player can play against in the game (Craig)
    private CheckersAI powerfulAI = new CheckersAI(5, 0.5F); 
    
    // In this test, the AI should solve a checkers puzzle.
    // Problème de jeu de dames. Classé 14e (sur 42) de la catégorie B du Championnat du monde de problémisme 2003
    // S. R. 2003
    // https://commons.wikimedia.org/wiki/File:Probl%C3%A8me_Jeu_de_dames_SR.gif
    // Author: Stephane8888
    [Fact]
    public void Puzzle() {
        Checkerboard board = Checkerboard.FromString(10,
            "++++++++++/" + 
            "++@+++++++/" + 
            "+@+++@++++/" + 
            "++@+++++@+/" + 
            "+++@+++@++/" + 
            "O+++O+O+++/" + 
            "+O+O+O+++@/" + 
            "++++O+++O+/" + 
            "+@++++++++/" + 
            "++++O+++++/", Player.White);
        Move move = powerfulAI.ChooseBestMove(board);
        Assert.True(Equals(move, new Move(new Step(0, 4, 1, 5))));
    }
}