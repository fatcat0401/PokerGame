namespace Poker.Kernel.Evaluation;

/// <summary>
/// Where each hand class ends inside the <c>[1, 7462]</c> strength space produced by the Cactus Kev
/// lookup table. Ported from the frozen legacy baseline
/// (<c>Logic/Fundamentals/LookupTable.cs</c> at tag <c>pokergame-migration-r0-2026-08-03</c>).
///
/// The counts behind these boundaries are the number of distinct five-card hand values:
/// 10 straight flushes, 156 quads, 156 full houses, 1277 flushes, 10 straights, 858 trips,
/// 858 two pairs, 2860 pairs and 1277 high cards — 7462 in total.
/// </summary>
internal static class HandRankBoundaries
{
    internal const int MaxRoyalFlush = 1;
    internal const int MaxStraightFlush = 10;
    internal const int MaxFourOfAKind = 166;
    internal const int MaxFullHouse = 322;
    internal const int MaxFlush = 1599;
    internal const int MaxStraight = 1609;
    internal const int MaxThreeOfAKind = 2467;
    internal const int MaxTwoPair = 3325;
    internal const int MaxPair = 6185;
    internal const int MaxHighCard = 7462;

    internal static HandCategory CategoryOf(int strength) => strength switch
    {
        <= 0 => throw new ArgumentOutOfRangeException(nameof(strength), strength, "Hand strength starts at 1."),
        <= MaxRoyalFlush => HandCategory.RoyalFlush,
        <= MaxStraightFlush => HandCategory.StraightFlush,
        <= MaxFourOfAKind => HandCategory.FourOfAKind,
        <= MaxFullHouse => HandCategory.FullHouse,
        <= MaxFlush => HandCategory.Flush,
        <= MaxStraight => HandCategory.Straight,
        <= MaxThreeOfAKind => HandCategory.ThreeOfAKind,
        <= MaxTwoPair => HandCategory.TwoPair,
        <= MaxPair => HandCategory.Pair,
        <= MaxHighCard => HandCategory.HighCard,
        _ => throw new ArgumentOutOfRangeException(nameof(strength), strength, "Hand strength ends at 7462."),
    };
}
