namespace Poker.Kernel.Evaluation;

/// <summary>
/// Why a hand could not be evaluated. These are expected rejections of caller-supplied cards, not
/// broken evaluator contracts, so they travel in <see cref="HandEvaluation"/> rather than as
/// exceptions.
/// </summary>
public enum HandEvaluationError
{
    /// <summary>No error; the evaluation succeeded.</summary>
    None = 0,

    /// <summary>The same card was supplied more than once, so the hand cannot exist.</summary>
    DuplicateCard = 1,

    /// <summary>A five-card hand is chosen from five, six or seven cards; nothing else.</summary>
    UnsupportedCardCount = 2,
}
