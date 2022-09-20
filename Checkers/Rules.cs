using JetBrains.Annotations;

namespace Checkers;

/// <summary>
/// A Rules object describes the size of the board, the initial setup,
/// the available moves (e. g. whether a piece can capture backwards or not) and the rules of the game.
/// </summary>
public struct Rules
{
    /// <summary>
    /// How many columns does the board have.
    /// </summary>
    public int SizeX { get; set; }
    /// <summary>
    /// How many rows does the board have.
    /// </summary>
    public int SizeY { get; set; }
    /// <summary>
    /// How many rows from the top & bottom to fill with pieces on setup.
    /// </summary>
    public int RowsFill { get; set; }
    /// <summary>
    /// Whether a man (not a king) can capture backwards or not.
    /// </summary>
    public bool CaptureBackwards { get; set; }
    /// <summary>
    /// If set to <i>false</i>, kings can only move one square (English draughts).
    /// </summary>
    public bool FreeKing { get; set; }
    /// <summary>
    /// If set to <i>false</i>, Black will make the first move (English draughts).
    /// </summary>
    public bool WhiteMovesFirst { get; set; }
    /// <summary>
    /// Determines what happens when a piece jumps to the last line
    /// during a long capture and can continue.
    /// </summary>
    public LastLineBehavior LastLineBehavior { get; set; }
    /// <summary>
    /// Determines whether a player must capture an enemy piece if they are able to
    /// and whether they must capture the maximum number of enemy pieces.
    /// </summary>
    public CaptureRules CaptureRules { get; set; }
}

/// <summary>
/// Determines whether a player must capture an enemy piece if they are able to
/// and whether they must capture the maximum number of enemy pieces.
/// </summary>
public enum CaptureRules
{
    /// <summary>
    /// The player has to capture the most enemy pieces,
    /// and if they can do it in more than one way,
    /// they should capture the most kings.
    /// </summary>
    CaptureTheMostKings,
    /// <summary>
    /// The player has to capture the most enemy pieces,
    /// and if they can do it in more than one way,
    /// they can choose any.
    /// </summary>
    CaptureTheMostPieces,
    /// <summary>
    /// The player has to capture if they can,
    /// but capturing the most pieces is not necessary.
    /// </summary>
    HaveToCapture,
    /// <summary>
    /// The player can avoid capturing an enemy piece.
    /// </summary>
    DontHaveToCapture
}

/// <summary>
/// Determines what happens when a man jumps to the last line
/// during a long capture and can continue.
/// </summary>
public enum LastLineBehavior
{
    /// <summary>
    /// The piece turns into a king and continues capturing as a king.
    /// </summary>
    CrownAndContinue,
    /// <summary>
    /// The piece turns into a king and stops.
    /// </summary>
    CrownAndStop,
    /// <summary>
    /// The piece continues capturing as a man and gets crowned once it has finished capturing.
    /// </summary>
    CrownAfterMoveFinished,
    /// <summary>
    /// The piece continues as a man and doesn't get crowned.
    /// </summary>
    DoNotCrown
}