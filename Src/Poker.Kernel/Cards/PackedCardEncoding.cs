namespace Poker.Kernel.Cards;

/// <summary>
/// The 32-bit card encoding behind Cactus Kev's evaluator, ported from the frozen legacy baseline
/// (<c>Logic/Fundamentals/Card.cs</c> at tag <c>pokergame-migration-r0-2026-08-03</c>).
///
/// <code>
///                   bitrank     suit rank   prime
///             +--------+--------+--------+--------+
///             |xxxbbbbb|bbbbbbbb|cdhsrrrr|xxpppppp|
///             +--------+--------+--------+--------+
/// </code>
///
/// <list type="number">
///   <item>p — prime of the rank (deuce = 2 … ace = 41), so a hand has a unique prime product.</item>
///   <item>r — rank index (deuce = 0 … ace = 12).</item>
///   <item>cdhs — one bit per suit, which makes a flush a single AND.</item>
///   <item>b — one bit at the card's rank, which makes a straight a bit-pattern lookup.</item>
/// </list>
///
/// This layout is an internal implementation detail: <see cref="Card"/> is the public boundary.
/// </summary>
internal static class PackedCardEncoding
{
    /// <summary>Prime per rank index, in ascending rank order. Deuce = 2 … ace = 41.</summary>
    internal static readonly int[] RankPrimes = [2, 3, 5, 7, 11, 13, 17, 19, 23, 29, 31, 37, 41];

    internal const int RankCount = 13;
    internal const int SuitCount = 4;

    /// <summary>Suit bit flags in <see cref="Suit"/> order: spades, hearts, diamonds, clubs.</summary>
    private static readonly int[] SuitFlags = [1, 2, 4, 8];

    private static readonly int[] PackedCards = BuildPackedCards();

    internal static int Pack(Rank rank, Suit suit)
    {
        int rankIndex = (int)rank;
        int suitIndex = (int)suit;

        ArgumentOutOfRangeException.ThrowIfGreaterThanOrEqual((uint)rankIndex, (uint)RankCount, nameof(rank));
        ArgumentOutOfRangeException.ThrowIfGreaterThanOrEqual((uint)suitIndex, (uint)SuitCount, nameof(suit));

        return PackedCards[(rankIndex * SuitCount) + suitIndex];
    }

    /// <summary>Multiplies the rank primes of every card, which identifies an unsuited hand uniquely.</summary>
    internal static int PrimeProductOfCards(ReadOnlySpan<int> packedCards)
    {
        int product = 1;
        foreach (int packedCard in packedCards)
        {
            product *= packedCard & 0xFF;
        }

        return product;
    }

    /// <summary>
    /// Multiplies the rank primes named by a 13-bit rank mask. Only valid where every rank is
    /// distinct, which is exactly the flush and straight cases.
    /// </summary>
    internal static int PrimeProductOfRankBits(int rankBits)
    {
        int product = 1;
        for (int rankIndex = 0; rankIndex < RankCount; rankIndex++)
        {
            if ((rankBits & (1 << rankIndex)) != 0)
            {
                product *= RankPrimes[rankIndex];
            }
        }

        return product;
    }

    private static int[] BuildPackedCards()
    {
        int[] packedCards = new int[RankCount * SuitCount];

        for (int rankIndex = 0; rankIndex < RankCount; rankIndex++)
        {
            for (int suitIndex = 0; suitIndex < SuitCount; suitIndex++)
            {
                int bitRank = 1 << rankIndex << 16;
                int suit = SuitFlags[suitIndex] << 12;
                int rank = rankIndex << 8;

                packedCards[(rankIndex * SuitCount) + suitIndex] = bitRank | suit | rank | RankPrimes[rankIndex];
            }
        }

        return packedCards;
    }
}
