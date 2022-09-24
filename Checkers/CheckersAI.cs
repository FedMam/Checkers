using System;

namespace Checkers; 

/// <summary>
/// Class that can play checkers on its own.
/// <br/> You can try playing checkers against it!
/// </summary>
public partial class CheckersAI {
    
    public int Depth { get; init; }
    public float Accuracy { get; init; }
    
    // In English draughts, kings are worth approx. 2 men.
    // In International checkers, kings are MUCH more powerful,
    // but unfortunately, I couldn't find anything about 
    // their value. My opinion is that they are worth about 5 men.
    public float KingCost { get; init; }
    
    // If set to true, then AI will spend time exploring
    // combinations that consist of forced moves and captures.
    public bool CalculateCombinations { get; init; }
    
    // Aggressive AIs overvalue enemy pieces
    // and strive to capture as much as they can.
    // Careful AIs (whose Aggressiveness is less than 1), 
    // on the other hand, prefer to save their own pieces.
    private float aggr;
    public float Aggressiveness {
        get => aggr;
        set {
            if (value > 0) aggr = value;
        }
    }

    // Advanced settings (one man cost is 1000).
    private float distToKingsRowCost = DIST_TO_KR_COST_DEFAULT;
    private float boardEdgeCost = BOARD_EDGE_COST_DEFAULT;
    private float centerSquareCost = CENTER_SQUARE_COST_DEFAULT;
    private float kingEdgeCost = KING_EDGE_COST_DEFAULT;

    // Default values for advanced settings
    private const float MAN_COST = 1000;
    private const float DIST_TO_KR_COST_DEFAULT = 75;
    private const float BOARD_EDGE_COST_DEFAULT = 10;
    private const float CENTER_SQUARE_COST_DEFAULT = 75;
    private const float KING_EDGE_COST_DEFAULT = 100;
    
    // Values defining centerSquares
    private const int CENTER_SQ_MIN_X = 2;
    private const int CENTER_SQ_MIN_Y = 4;

    /// <summary>
    /// Configure some values that the AI uses to evaluate position.
    /// Call without parameters to reset these values to default.
    /// A piece on the board costs 1000 points.
    /// </summary>
    /// <param name="distToKRCost">Points for how a man is close to the last line (default: 75)</param>
    /// <param name="centerSquareCost">Poins for a piece controlling a center square. (default: 75)</param>
    /// <param name="boardEdgeCost">Additional points if a man is on the edge of the board (default: 10)</param>
    /// <param name="kingEdgeCost">Points if a king is on the edge of the board (default: 100).
    /// <br/>Note that it gets multiplied by KingsCost.</param>
    public void AdvancedSettings(float distToKRCost = DIST_TO_KR_COST_DEFAULT,
        float centerSquareCost = CENTER_SQUARE_COST_DEFAULT,
        float boardEdgeCost = BOARD_EDGE_COST_DEFAULT,
        float kingEdgeCost = KING_EDGE_COST_DEFAULT) {
        this.distToKingsRowCost = distToKRCost;
        this.boardEdgeCost = boardEdgeCost;
        this.centerSquareCost = centerSquareCost;
        this.kingEdgeCost = kingEdgeCost;
    }

    public CheckersAI(int depth, float accuracy, 
        float kingCost = 5F, float aggr = 1,
        bool combinations = true) {
        Depth = depth;
        Accuracy = accuracy;
        KingCost = kingCost;
        if (aggr > 0) this.aggr = aggr;
        else this.aggr = 1;
        CalculateCombinations = combinations;
    }

    public float Evaluate(Checkerboard board, Player player) {
        GameState gameState = GameMechanics.DetermineGameState(board);
        if (gameState != GameState.InProcess) {
            switch (gameState) {
                case GameState.Draw: return 0;
                case GameState.WhiteWon:
                    return player == Player.White ? 100000000 : -100000000;
                case GameState.BlackWon:
                    return player == Player.Black ? 100000000 : -100000000;
            }
        }

        Player opponent = player == Player.White ? Player.Black : Player.White;
        
        float evaluation = 0;
        for (int x = 0; x < board.Size; x++) {
            for (int y = 0; y < board.Size; y++) {
                if (GameMechanics.IsMan(board[x, y])) {
                    if (GameMechanics.Side(board[x, y]) == player) {
                        // We add points for our pieces...
                        evaluation += EvaluatePiecePosition(board, player, x, y);
                    }
                    else {
                        // ...and subtract points for enemy pieces.
                        evaluation -= EvaluatePiecePosition(board, opponent, x, y) * aggr;
                    }
                }
                else if (GameMechanics.IsKing(board[x, y])) {
                    if (GameMechanics.Side(board[x, y]) == player)
                        evaluation += EvaluateKingPosition(board, x, y);
                    else evaluation -= EvaluateKingPosition(board, x, y) * aggr;
                }
            }
        }
        return evaluation;
    }

    private float EvaluatePiecePosition(Checkerboard board, Player player, int x, int y) {
        // The position evaluation system is very simple.
        
        // Firstly, we add points for every piece left.
        float evaluation = MAN_COST;
        
        // Secondly, we evaluate how close the men are to the last diagonal.
        if (player == Player.White)
            evaluation += distToKingsRowCost * Math.Max(0, y - board.Size + board.Size / 2 - 1);
        else evaluation += distToKingsRowCost * Math.Max(0, board.Size / 2 - 2 - y);
        // Some points if a man is standing on the edge of the board
        // and thus is protected from being captured.
        if (x == 0 || x == board.Size - 1)
            evaluation += boardEdgeCost;
        // Finally, we add points for all pieces controlling the center squares.
        if (x >= CENTER_SQ_MIN_X && x < board.Size - CENTER_SQ_MIN_X &&
            y >= CENTER_SQ_MIN_Y && y < board.Size -  CENTER_SQ_MIN_Y)
            evaluation += centerSquareCost;
        
        return evaluation;
    }

    private float EvaluateKingPosition(Checkerboard board, int x, int y) {
        // Points for the existence of the king.
        float evaluation = KingCost * 1000;
        // Kings aren't rewarded for being close to the last line.
        if (x >= CENTER_SQ_MIN_X && x <= board.Size - CENTER_SQ_MIN_X &&
            y >= CENTER_SQ_MIN_Y && y <= board.Size - CENTER_SQ_MIN_Y)
            evaluation += KingCost * centerSquareCost;
        // Hovewer they are rewarded for standing at the edge of the board.
        if (x == 0 || x == board.Size - 1 || y == 0 || y == board.Size - 1)
            evaluation += KingCost * kingEdgeCost;
        return evaluation;
    }
}