using Poker.Kernel.Cards;

namespace Poker.Kernel.Evaluation;

/// <summary>
/// Ranks the best five-card hand available from a set of cards. Stateless: the same cards always
/// produce the same ranking.
/// </summary>
public interface IHandEvaluator
{
    /// <summary>
    /// Ranks the best five-card hand contained in <paramref name="cards"/>. Callers combine their
    /// own hole cards and board; the evaluator has no notion of which is which.
    /// </summary>
    HandEvaluation Evaluate(IReadOnlyList<Card> cards);
}
