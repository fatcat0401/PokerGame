namespace Poker.Kernel.Cards;

/// <summary>
/// A single playing card: an immutable value defined entirely by its rank and suit.
/// </summary>
public readonly record struct Card(Rank Rank, Suit Suit)
{
    private const string RankSymbols = "23456789TJQKA";
    private const string SuitSymbols = "shdc";

    /// <summary>Dense index in <c>[0, 52)</c>, used for duplicate detection and card sets.</summary>
    internal int DeckIndex => ((int)Rank * PackedCardEncoding.SuitCount) + (int)Suit;

    /// <summary>The evaluator's packed representation. Internal: callers work with rank and suit.</summary>
    internal int PackedValue => PackedCardEncoding.Pack(Rank, Suit);

    /// <summary>
    /// Reads the canonical two-character form, for example <c>"As"</c> or <c>"Td"</c>: an uppercase
    /// rank symbol followed by a lowercase suit symbol. Unrecognised text is rejected rather than
    /// throwing, because parsing external text is an expected failure.
    /// </summary>
    public static bool TryParse(string? text, out Card card)
    {
        card = default;

        if (text is not { Length: 2 })
        {
            return false;
        }

        int rankIndex = RankSymbols.IndexOf(text[0], StringComparison.Ordinal);
        int suitIndex = SuitSymbols.IndexOf(text[1], StringComparison.Ordinal);

        if (rankIndex < 0 || suitIndex < 0)
        {
            return false;
        }

        card = new Card((Rank)rankIndex, (Suit)suitIndex);
        return true;
    }

    public override string ToString() => $"{RankSymbols[(int)Rank]}{SuitSymbols[(int)Suit]}";
}
