using Poker.Kernel.Cards;
using Poker.Kernel.Evaluation;

namespace Poker.Kernel.Tests.Evaluation;

/// <summary>
/// Characterization tests: every row was produced by the legacy evaluator frozen at
/// <c>pokergame-migration-r0-2026-08-03</c>. They prove the migrated evaluator reproduces the
/// legacy hand values and classes for five-, six- and seven-card hands. They are not independent
/// correctness evidence — <see cref="HandRankingDistributionTests"/> owns that.
/// </summary>
public sealed class HandEvaluatorParityTests
{
    private const string FixturePath = "Fixtures/Evaluator/hand-parity-r0.csv";

    private readonly IHandEvaluator _evaluator = new CactusKevHandEvaluator();

    public static TheoryData<string, int, int> LegacyHandValues()
    {
        TheoryData<string, int, int> rows = [];

        foreach (string line in File.ReadLines(FixturePath))
        {
            if (line.StartsWith('#') || line.StartsWith("cards,", StringComparison.Ordinal))
            {
                continue;
            }

            string[] fields = line.Split(',');
            rows.Add(fields[0], int.Parse(fields[1]), int.Parse(fields[2]));
        }

        return rows;
    }

    [Fact]
    public void The_parity_fixture_covers_every_evaluation_path_and_hand_class()
    {
        TheoryData<string, int, int> rows = LegacyHandValues();
        List<string> hands = [.. File.ReadLines(FixturePath).Where(line => !line.StartsWith('#') && !line.StartsWith("cards,", StringComparison.Ordinal))];

        Assert.NotEmpty(rows);
        Assert.Equal(3, hands.Select(row => row.Split(',')[0].Split(' ').Length).Distinct().Count());
        Assert.Equal(
            Enum.GetValues<HandCategory>().Length,
            hands.Select(row => row.Split(',')[2]).Distinct().Count());
    }

    [Theory]
    [MemberData(nameof(LegacyHandValues))]
    public void The_migrated_evaluator_reproduces_the_legacy_hand_value(string hand, int expectedStrength, int expectedHandClass)
    {
        Card[] cards = [.. hand.Split(' ').Select(text => Card.TryParse(text, out Card card)
            ? card
            : throw new InvalidOperationException($"Fixture row '{hand}' contains invalid card '{text}'."))];

        HandEvaluation evaluation = _evaluator.Evaluate(cards);

        Assert.True(evaluation.IsSuccess, $"'{hand}' should evaluate: {evaluation.Error}.");
        Assert.Equal(expectedStrength, evaluation.Ranking.Strength);
        Assert.Equal((HandCategory)expectedHandClass, evaluation.Ranking.Category);
    }
}
