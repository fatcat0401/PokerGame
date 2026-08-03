namespace Poker.Kernel.Evaluation;

/// <summary>
/// Outcome of evaluating a set of cards: either a <see cref="HandRanking"/> or the reason the cards
/// could not form a hand.
/// </summary>
public readonly record struct HandEvaluation
{
    private HandEvaluation(bool isSuccess, HandRanking ranking, HandEvaluationError error)
    {
        IsSuccess = isSuccess;
        Ranking = ranking;
        Error = error;
    }

    public bool IsSuccess { get; }

    /// <summary>The ranking; meaningful only when <see cref="IsSuccess"/> is <see langword="true"/>.</summary>
    public HandRanking Ranking { get; }

    /// <summary><see cref="HandEvaluationError.None"/> when <see cref="IsSuccess"/> is <see langword="true"/>.</summary>
    public HandEvaluationError Error { get; }

    internal static HandEvaluation Ranked(HandRanking ranking) =>
        new(isSuccess: true, ranking, HandEvaluationError.None);

    internal static HandEvaluation Rejected(HandEvaluationError error) =>
        new(isSuccess: false, default, error);
}
