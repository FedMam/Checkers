namespace Checkers; 

// A move.
// It can consist of multiple steps (see below)
// if it is a long capture.
// After executed, the another player is to make their move.
public readonly struct Move {
    public int StepCount { get => steps.Length; }

    private readonly Step[] steps;
    public Step this[int index] => steps[index];

    public override bool Equals(object? obj) {
        if (!(obj is Move)) return false;
        if (((Move)obj).StepCount != StepCount) return false;
        for (int i = 0; i < StepCount; i++)
            if (!steps[i].Equals(((Move)obj)[i]))
                return false;
        return true;
    }

    public override int GetHashCode() {
        int hashCode = 0;
        foreach (Step step in steps) {
            hashCode ^= step.GetHashCode();
        }
        return hashCode;
    }

    public Move(Step[] steps) {
        this.steps = steps;
    }

    public Move(Step step) {
        this.steps = new[] { step };
    }
}

// A step is a single movement of a piece.
// A long capture consists of multiple Step objects, as shown below (+ means empty cell).
// +++++ The O captures two 0's.
// +0+0+ Capturing one of the 0's is a step.
// O++++ This move has 2 steps.
// CaptureX and CaptureY is for the move of a king ("damka"),
// because the piece it captures can stand in multiple spots.
public record Step(int StartX, int StartY,
    int FinishX, int FinishY,
    int CaptureX = -1, int CaptureY = -1);