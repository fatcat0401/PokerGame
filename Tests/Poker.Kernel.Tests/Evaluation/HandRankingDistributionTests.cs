using Poker.Kernel.Cards;
using Poker.Kernel.Evaluation;

namespace Poker.Kernel.Tests.Evaluation;

/// <summary>
/// Correctness evidence independent of the legacy baseline: evaluating all 2,598,960 five-card
/// hands must reproduce the textbook distribution of distinct poker hand values. A lookup table
/// with a missing, duplicated or misplaced entry cannot satisfy these counts.
/// </summary>
public sealed class HandRankingDistributionTests
{
    private const int FiveCardHandCount = 2_598_960;

    private static readonly Dictionary<HandCategory, int> ExpectedDistinctValues = new()
    {
        [HandCategory.RoyalFlush] = 1,
        [HandCategory.StraightFlush] = 9,
        [HandCategory.FourOfAKind] = 156,
        [HandCategory.FullHouse] = 156,
        [HandCategory.Flush] = 1277,
        [HandCategory.Straight] = 10,
        [HandCategory.ThreeOfAKind] = 858,
        [HandCategory.TwoPair] = 858,
        [HandCategory.Pair] = 2860,
        [HandCategory.HighCard] = 1277,
    };

    [Fact]
    public void Every_five_card_hand_maps_onto_the_7462_distinct_poker_hand_values()
    {
        IHandEvaluator evaluator = new CactusKevHandEvaluator();
        Card[] deck = StandardDeck();

        HashSet<int> distinctStrengths = [];
        Dictionary<HandCategory, HashSet<int>> distinctByCategory = [];
        int handCount = 0;

        for (int a = 0; a < deck.Length - 4; a++)
        {
            for (int b = a + 1; b < deck.Length - 3; b++)
            {
                for (int c = b + 1; c < deck.Length - 2; c++)
                {
                    for (int d = c + 1; d < deck.Length - 1; d++)
                    {
                        for (int e = d + 1; e < deck.Length; e++)
                        {
                            HandEvaluation evaluation =
                                evaluator.Evaluate([deck[a], deck[b], deck[c], deck[d], deck[e]]);

                            Assert.True(evaluation.IsSuccess);

                            HandRanking ranking = evaluation.Ranking;
                            distinctStrengths.Add(ranking.Strength);

                            if (!distinctByCategory.TryGetValue(ranking.Category, out HashSet<int>? strengths))
                            {
                                strengths = [];
                                distinctByCategory[ranking.Category] = strengths;
                            }

                            strengths.Add(ranking.Strength);
                            handCount++;
                        }
                    }
                }
            }
        }

        Assert.Equal(FiveCardHandCount, handCount);
        Assert.Equal(HandRanking.WeakestStrength, distinctStrengths.Count);
        Assert.Equal(HandRanking.StrongestStrength, distinctStrengths.Min());
        Assert.Equal(HandRanking.WeakestStrength, distinctStrengths.Max());

        Assert.Equal(
            ExpectedDistinctValues,
            distinctByCategory.ToDictionary(entry => entry.Key, entry => entry.Value.Count));
    }

    [Fact]
    public void Hand_categories_are_ordered_by_the_strength_they_cover()
    {
        IHandEvaluator evaluator = new CactusKevHandEvaluator();

        HandRanking[] descendingExamples =
        [
            Rank(evaluator, "As", "Ks", "Qs", "Js", "Ts"), // royal flush
            Rank(evaluator, "9s", "8s", "7s", "6s", "5s"), // straight flush
            Rank(evaluator, "Ah", "As", "Ad", "Ac", "Kh"), // four of a kind
            Rank(evaluator, "Kh", "Ks", "Kd", "2c", "2h"), // full house
            Rank(evaluator, "Ah", "Kh", "9h", "5h", "3h"), // flush
            Rank(evaluator, "9c", "8d", "7h", "6s", "5c"), // straight
            Rank(evaluator, "7h", "7s", "7d", "Kc", "2h"), // three of a kind
            Rank(evaluator, "Ah", "As", "Kd", "Kc", "2h"), // two pair
            Rank(evaluator, "9h", "9s", "Ad", "7c", "4h"), // pair
            Rank(evaluator, "Ah", "Qs", "Td", "8c", "6h"), // high card
        ];

        for (int i = 1; i < descendingExamples.Length; i++)
        {
            Assert.True(
                descendingExamples[i - 1] > descendingExamples[i],
                $"{descendingExamples[i - 1].Category} must beat {descendingExamples[i].Category}.");
        }
    }

    private static HandRanking Rank(IHandEvaluator evaluator, params string[] cards)
    {
        HandEvaluation evaluation = evaluator.Evaluate(
        [
            .. cards.Select(text => Card.TryParse(text, out Card card)
                ? card
                : throw new ArgumentException($"'{text}' is not a card.", nameof(cards)))
        ]);

        Assert.True(evaluation.IsSuccess);
        return evaluation.Ranking;
    }

    private static Card[] StandardDeck() =>
    [
        .. from rank in Enum.GetValues<Rank>()
           from suit in Enum.GetValues<Suit>()
           select new Card(rank, suit)
    ];
}
