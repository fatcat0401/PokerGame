using Poker.Kernel.Cards;

namespace Poker.Kernel.Evaluation;

/// <summary>
/// Hand evaluator using Cactus Kev's algorithm (http://suffe.cool/poker/evaluator.html), ported
/// from the frozen legacy baseline (<c>Logic/Fundamentals/Evaluator.cs</c> at tag
/// <c>pokergame-migration-r0-2026-08-03</c>) behind a validating boundary.
///
/// The legacy evaluator skipped input validation "because that's cycles" and threw
/// <c>KeyNotFoundException</c> from inside the lookup table when a card appeared twice. Duplicate
/// and card-count checks now happen first and are reported as
/// <see cref="HandEvaluationError"/> values.
/// </summary>
public sealed class CactusKevHandEvaluator : IHandEvaluator
{
    private const int MadeHandSize = 5;
    private const int MaximumEvaluableCards = 7;

    // The table is immutable once built and costs noticeably more than an evaluation, so every
    // evaluator instance shares one.
    private static readonly HandRankLookupTable SharedLookupTable = new();

    public HandEvaluation Evaluate(IReadOnlyList<Card> cards)
    {
        ArgumentNullException.ThrowIfNull(cards);

        if (cards.Count is < MadeHandSize or > MaximumEvaluableCards)
        {
            return HandEvaluation.Rejected(HandEvaluationError.UnsupportedCardCount);
        }

        if (ContainsDuplicate(cards))
        {
            return HandEvaluation.Rejected(HandEvaluationError.DuplicateCard);
        }

        int[] packedCards = [.. cards.Select(card => card.PackedValue)];

        int strength = packedCards.Length == MadeHandSize
            ? StrengthOfFive(packedCards)
            : StrengthOfBestFive(packedCards);

        return HandEvaluation.Ranked(HandRanking.FromStrength(strength));
    }

    private static bool ContainsDuplicate(IReadOnlyList<Card> cards)
    {
        ulong seen = 0;

        foreach (Card card in cards)
        {
            ulong cardBit = 1UL << card.DeckIndex;
            if ((seen & cardBit) != 0)
            {
                return true;
            }

            seen |= cardBit;
        }

        return false;
    }

    /// <summary>
    /// Strength of exactly five cards. A flush is detected by ANDing the suit bits; because all five
    /// ranks are then distinct, the rank bitmask alone identifies the hand. Everything else is
    /// identified by the prime product of the cards.
    /// </summary>
    private static int StrengthOfFive(int[] packedCards)
    {
        bool isFlush = (packedCards[0] & packedCards[1] & packedCards[2] & packedCards[3] & packedCards[4] & 0xF000) != 0;

        if (isFlush)
        {
            int rankBits = (packedCards[0] | packedCards[1] | packedCards[2] | packedCards[3] | packedCards[4]) >> 16;
            return SharedLookupTable.FlushStrength(PackedCardEncoding.PrimeProductOfRankBits(rankBits));
        }

        return SharedLookupTable.UnsuitedStrength(PackedCardEncoding.PrimeProductOfCards(packedCards));
    }

    /// <summary>Best of every five-card subset, for six- and seven-card hands.</summary>
    private static int StrengthOfBestFive(int[] packedCards)
    {
        int best = HandRankBoundaries.MaxHighCard;

        foreach (int[] madeHand in Combinatorics.Combinations(packedCards, MadeHandSize))
        {
            int strength = StrengthOfFive(madeHand);
            if (strength < best)
            {
                best = strength;
            }
        }

        return best;
    }
}
