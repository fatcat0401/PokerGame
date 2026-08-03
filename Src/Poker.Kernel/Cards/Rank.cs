namespace Poker.Kernel.Cards;

/// <summary>
/// Card rank in ascending poker order. The underlying values are the rank indexes used by the
/// packed card encoding and the hand-rank lookup table, so they are part of the evaluation
/// contract and must not be renumbered.
/// </summary>
public enum Rank
{
    Two = 0,
    Three = 1,
    Four = 2,
    Five = 3,
    Six = 4,
    Seven = 5,
    Eight = 6,
    Nine = 7,
    Ten = 8,
    Jack = 9,
    Queen = 10,
    King = 11,
    Ace = 12,
}
