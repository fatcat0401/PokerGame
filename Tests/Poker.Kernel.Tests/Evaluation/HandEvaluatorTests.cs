using Poker.Kernel.Cards;
using Poker.Kernel.Evaluation;

namespace Poker.Kernel.Tests.Evaluation;

public sealed class HandEvaluatorTests
{
    // Tests exercise the consumer-facing contract, so the subject is typed as IHandEvaluator.
    private readonly IHandEvaluator _evaluator = new CactusKevHandEvaluator();

    [Fact]
    public void A_royal_flush_is_the_strongest_possible_hand()
    {
        HandRanking ranking = Evaluate("As", "Ks", "Qs", "Js", "Ts");

        Assert.Equal(HandRanking.StrongestStrength, ranking.Strength);
        Assert.Equal(HandCategory.RoyalFlush, ranking.Category);
    }

    [Fact]
    public void Seven_high_is_the_weakest_possible_hand()
    {
        HandRanking ranking = Evaluate("7c", "5d", "4h", "3s", "2c");

        Assert.Equal(HandRanking.WeakestStrength, ranking.Strength);
        Assert.Equal(HandCategory.HighCard, ranking.Category);
    }

    [Fact]
    public void Six_cards_are_scored_by_their_best_five()
    {
        HandRanking ranking = Evaluate("Ah", "Kd", "Qs", "Js", "Ts", "9h");

        Assert.Equal(HandCategory.Straight, ranking.Category);
    }

    [Fact]
    public void Seven_cards_are_scored_by_their_best_five()
    {
        // The hole cards are worthless; the royal flush sits entirely on the board.
        HandRanking ranking = Evaluate("2h", "7c", "As", "Ks", "Qs", "Js", "Ts");

        Assert.Equal(HandRanking.StrongestStrength, ranking.Strength);
        Assert.Equal(HandCategory.RoyalFlush, ranking.Category);
    }

    [Fact]
    public void The_wheel_is_a_five_high_straight()
    {
        HandRanking ranking = Evaluate("5c", "4d", "3h", "2s", "Ac");

        Assert.Equal(HandCategory.Straight, ranking.Category);
        Assert.True(ranking < Evaluate("6c", "5d", "4h", "3s", "2c"), "the wheel is the weakest straight");
    }

    [Fact]
    public void Stronger_hand_categories_beat_weaker_ones()
    {
        HandRanking quads = Evaluate("Ah", "As", "Ad", "Ac", "2h");
        HandRanking fullHouse = Evaluate("Kh", "Ks", "Kd", "2c", "2h");

        Assert.True(quads > fullHouse, "four of a kind beats a full house");
        Assert.Equal(HandCategory.FourOfAKind, quads.Category);
        Assert.Equal(HandCategory.FullHouse, fullHouse.Category);
    }

    [Fact]
    public void Kickers_break_ties_inside_a_category()
    {
        HandRanking kingKicker = Evaluate("Ah", "As", "Ad", "Ac", "Kh");
        HandRanking deuceKicker = Evaluate("Ah", "As", "Ad", "Ac", "2h");

        Assert.True(kingKicker > deuceKicker, "the higher kicker wins with the same quads");
        Assert.Equal(kingKicker.Category, deuceKicker.Category);
    }

    [Fact]
    public void The_same_five_cards_rank_equally_whatever_their_order()
    {
        Assert.Equal(Evaluate("Ah", "As", "Kd", "Kc", "2h"), Evaluate("2h", "Kc", "As", "Kd", "Ah"));
    }

    [Fact]
    public void A_card_appearing_twice_is_rejected_as_a_duplicate()
    {
        // Legacy defect F3/E2: overlapping hole and board cards threw KeyNotFoundException deep
        // inside the lookup table instead of reporting an invalid hand.
        HandEvaluation evaluation = _evaluator.Evaluate(Cards("Ah", "Kd", "Ah", "7c", "2s"));

        Assert.False(evaluation.IsSuccess);
        Assert.Equal(HandEvaluationError.DuplicateCard, evaluation.Error);
    }

    [Theory]
    [InlineData(0)]
    [InlineData(4)]
    [InlineData(8)]
    public void Only_five_six_or_seven_cards_can_be_evaluated(int cardCount)
    {
        Card[] cards = [.. Cards("As", "Ks", "Qs", "Js", "Ts", "9s", "8s", "7s").Take(cardCount)];

        HandEvaluation evaluation = _evaluator.Evaluate(cards);

        Assert.False(evaluation.IsSuccess);
        Assert.Equal(HandEvaluationError.UnsupportedCardCount, evaluation.Error);
    }

    private HandRanking Evaluate(params string[] cards)
    {
        HandEvaluation evaluation = _evaluator.Evaluate(Cards(cards));

        Assert.True(evaluation.IsSuccess, $"'{string.Join(' ', cards)}' should evaluate: {evaluation.Error}.");
        return evaluation.Ranking;
    }

    private static Card[] Cards(params string[] cards) =>
    [
        .. cards.Select(text =>
            Card.TryParse(text, out Card card) ? card : throw new ArgumentException($"'{text}' is not a card.", nameof(cards)))
    ];
}
