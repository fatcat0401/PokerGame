namespace Poker.Kernel.Evaluation;

/// <summary>
/// Hand class in descending strength order. The underlying values match the legacy rank classes
/// recorded in the R2 parity fixture, so the numbering is part of the migration contract.
/// A royal flush is reported separately from the other straight flushes because players name it
/// separately, not because the evaluator treats it as a different hand type.
/// </summary>
public enum HandCategory
{
    RoyalFlush = 0,
    StraightFlush = 1,
    FourOfAKind = 2,
    FullHouse = 3,
    Flush = 4,
    Straight = 5,
    ThreeOfAKind = 6,
    TwoPair = 7,
    Pair = 8,
    HighCard = 9,
}
