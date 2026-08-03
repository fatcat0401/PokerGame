using Poker.Kernel.Cards;

namespace Poker.Kernel.Evaluation;

/// <summary>
/// Maps a five-card hand's prime product to its distinct hand value in <c>[1, 7462]</c>, where 1 is
/// a royal flush. Ported from the frozen legacy baseline
/// (<c>Logic/Fundamentals/LookupTable.cs</c> at tag <c>pokergame-migration-r0-2026-08-03</c>).
///
/// Two tables are needed because a flush and an unsuited hand can share a rank pattern: the flush
/// table is keyed by the prime product of five distinct ranks, the unsuited table by the prime
/// product of the actual cards.
/// </summary>
internal sealed class HandRankLookupTable
{
    /// <summary>
    /// Straight-flush rank patterns from ace-high down to the five-high wheel. The wheel breaks the
    /// bit sequence because the ace is the high bit, so it is listed explicitly last.
    /// </summary>
    private static readonly int[] StraightRankPatterns =
    [
        0b1_1111_0000_0000, // royal
        0b0_1111_1000_0000,
        0b0_0111_1100_0000,
        0b0_0011_1110_0000,
        0b0_0001_1111_0000,
        0b0_0000_1111_1000,
        0b0_0000_0111_1100,
        0b0_0000_0011_1110,
        0b0_0000_0001_1111,
        0b1_0000_0000_1111, // five high, the wheel
    ];

    private readonly Dictionary<int, int> _flushStrengths = [];
    private readonly Dictionary<int, int> _unsuitedStrengths = [];

    internal HandRankLookupTable()
    {
        int[] flushPatterns = FlushRankPatterns();

        AddFlushes(flushPatterns);
        AddStraightsAndHighCards(flushPatterns);
        AddMultiples();
    }

    /// <summary>Strength of five suited cards, keyed by the prime product of their distinct ranks.</summary>
    internal int FlushStrength(int rankBitsPrimeProduct) => _flushStrengths[rankBitsPrimeProduct];

    /// <summary>Strength of five unsuited cards, keyed by the prime product of the cards themselves.</summary>
    internal int UnsuitedStrength(int cardPrimeProduct) => _unsuitedStrengths[cardPrimeProduct];

    /// <summary>
    /// Every five-distinct-rank pattern that is not a straight, strongest first. Generated from the
    /// lexicographic bit-permutation sequence, which already emits them in poker order.
    /// </summary>
    private static int[] FlushRankPatterns()
    {
        const int distinctRankPatternCount = 1277;

        List<int> patterns = new(distinctRankPatternCount);
        using IEnumerator<int> sequence = LexicographicallyNextBitSequences(0b11111).GetEnumerator();

        // The sequence walks straights and non-straights alike, so it must run past both.
        int candidateCount = (distinctRankPatternCount + StraightRankPatterns.Length) - 1;
        for (int i = 0; i < candidateCount; i++)
        {
            sequence.MoveNext();
            int pattern = sequence.Current;

            if (!Array.Exists(StraightRankPatterns, straight => straight == pattern))
            {
                patterns.Add(pattern);
            }
        }

        // The generator counts upward from the weakest pattern; poker ranks downward from the best.
        patterns.Reverse();
        return [.. patterns];
    }

    private void AddFlushes(int[] flushPatterns)
    {
        int strength = HandRankBoundaries.MaxRoyalFlush;
        foreach (int straightFlush in StraightRankPatterns)
        {
            _flushStrengths[PackedCardEncoding.PrimeProductOfRankBits(straightFlush)] = strength;
            strength++;
        }

        // Plain flushes resume immediately below the weakest full house.
        strength = HandRankBoundaries.MaxFullHouse + 1;
        foreach (int flush in flushPatterns)
        {
            _flushStrengths[PackedCardEncoding.PrimeProductOfRankBits(flush)] = strength;
            strength++;
        }
    }

    private void AddStraightsAndHighCards(int[] highCardPatterns)
    {
        int strength = HandRankBoundaries.MaxFlush + 1;
        foreach (int straight in StraightRankPatterns)
        {
            _unsuitedStrengths[PackedCardEncoding.PrimeProductOfRankBits(straight)] = strength;
            strength++;
        }

        strength = HandRankBoundaries.MaxPair + 1;
        foreach (int highCard in highCardPatterns)
        {
            _unsuitedStrengths[PackedCardEncoding.PrimeProductOfRankBits(highCard)] = strength;
            strength++;
        }
    }

    /// <summary>Four of a kind, full house, three of a kind, two pair and one pair.</summary>
    private void AddMultiples()
    {
        int[] ranksHighestFirst = [.. Enumerable.Range(0, PackedCardEncoding.RankCount).Reverse()];

        int strength = HandRankBoundaries.MaxStraightFlush + 1;
        foreach (int quadRank in ranksHighestFirst)
        {
            foreach (int kicker in ranksHighestFirst.Where(rank => rank != quadRank))
            {
                int primeProduct = Power(PackedCardEncoding.RankPrimes[quadRank], 4)
                    * PackedCardEncoding.RankPrimes[kicker];
                _unsuitedStrengths[primeProduct] = strength;
                strength++;
            }
        }

        strength = HandRankBoundaries.MaxFourOfAKind + 1;
        foreach (int tripsRank in ranksHighestFirst)
        {
            foreach (int pairRank in ranksHighestFirst.Where(rank => rank != tripsRank))
            {
                int primeProduct = Power(PackedCardEncoding.RankPrimes[tripsRank], 3)
                    * Power(PackedCardEncoding.RankPrimes[pairRank], 2);
                _unsuitedStrengths[primeProduct] = strength;
                strength++;
            }
        }

        strength = HandRankBoundaries.MaxStraight + 1;
        foreach (int tripsRank in ranksHighestFirst)
        {
            int[] kickers = [.. ranksHighestFirst.Where(rank => rank != tripsRank)];
            foreach (int[] kickerPair in Combinatorics.Combinations(kickers, 2))
            {
                int primeProduct = Power(PackedCardEncoding.RankPrimes[tripsRank], 3)
                    * PackedCardEncoding.RankPrimes[kickerPair[0]]
                    * PackedCardEncoding.RankPrimes[kickerPair[1]];
                _unsuitedStrengths[primeProduct] = strength;
                strength++;
            }
        }

        strength = HandRankBoundaries.MaxThreeOfAKind + 1;
        foreach (int[] pairRanks in Combinatorics.Combinations(ranksHighestFirst, 2))
        {
            foreach (int kicker in ranksHighestFirst.Where(rank => rank != pairRanks[0] && rank != pairRanks[1]))
            {
                int primeProduct = Power(PackedCardEncoding.RankPrimes[pairRanks[0]], 2)
                    * Power(PackedCardEncoding.RankPrimes[pairRanks[1]], 2)
                    * PackedCardEncoding.RankPrimes[kicker];
                _unsuitedStrengths[primeProduct] = strength;
                strength++;
            }
        }

        strength = HandRankBoundaries.MaxTwoPair + 1;
        foreach (int pairRank in ranksHighestFirst)
        {
            int[] kickers = [.. ranksHighestFirst.Where(rank => rank != pairRank)];
            foreach (int[] kickerTriple in Combinatorics.Combinations(kickers, 3))
            {
                int primeProduct = Power(PackedCardEncoding.RankPrimes[pairRank], 2)
                    * PackedCardEncoding.RankPrimes[kickerTriple[0]]
                    * PackedCardEncoding.RankPrimes[kickerTriple[1]]
                    * PackedCardEncoding.RankPrimes[kickerTriple[2]];
                _unsuitedStrengths[primeProduct] = strength;
                strength++;
            }
        }
    }

    private static int Power(int value, int exponent)
    {
        int result = 1;
        for (int i = 0; i < exponent; i++)
        {
            result *= value;
        }

        return result;
    }

    /// <summary>
    /// Next integer with the same population count, from
    /// http://www-graphics.stanford.edu/~seander/bithacks.html#NextBitPermutation. It emits
    /// five-bit rank patterns in ascending poker order, so no sorting is needed afterwards.
    /// </summary>
    private static IEnumerable<int> LexicographicallyNextBitSequences(int bits)
    {
        int current = bits;

        while (true)
        {
            int rippled = (current | (current - 1)) + 1;
            int shifted = ((rippled & -rippled) / (current & -current)) >> 1;
            current = rippled | (shifted - 1);

            yield return current;
        }
    }
}
