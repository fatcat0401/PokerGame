namespace Poker.Kernel.Evaluation;

/// <summary>
/// The strength of a made five-card poker hand.
///
/// <see cref="Strength"/> keeps the legacy Cactus Kev numbering, where <b>1 is the strongest hand</b>
/// and 7462 the weakest, because parity fixtures and future replay artifacts are recorded against
/// it. Comparison deliberately runs the other way: <c>a &gt; b</c> means "a wins the pot", so callers
/// never have to remember that the raw number is inverted.
/// </summary>
public readonly record struct HandRanking : IComparable<HandRanking>
{
    /// <summary>Strength of a royal flush, the strongest hand.</summary>
    public const int StrongestStrength = HandRankBoundaries.MaxRoyalFlush;

    /// <summary>Strength of seven-high, the weakest hand.</summary>
    public const int WeakestStrength = HandRankBoundaries.MaxHighCard;

    private HandRanking(int strength, HandCategory category)
    {
        Strength = strength;
        Category = category;
    }

    /// <summary>Distinct hand value in <c>[1, 7462]</c>; lower is stronger.</summary>
    public int Strength { get; }

    public HandCategory Category { get; }

    internal static HandRanking FromStrength(int strength) =>
        new(strength, HandRankBoundaries.CategoryOf(strength));

    public int CompareTo(HandRanking other) => other.Strength.CompareTo(Strength);

    public static bool operator <(HandRanking left, HandRanking right) => left.CompareTo(right) < 0;

    public static bool operator <=(HandRanking left, HandRanking right) => left.CompareTo(right) <= 0;

    public static bool operator >(HandRanking left, HandRanking right) => left.CompareTo(right) > 0;

    public static bool operator >=(HandRanking left, HandRanking right) => left.CompareTo(right) >= 0;
}
