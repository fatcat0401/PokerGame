namespace Poker.Kernel.Cards;

/// <summary>
/// Card suit. Suits have no poker ranking, so these values carry no ordering meaning; the suit bit
/// flags required by the packed encoding live in <see cref="PackedCardEncoding"/>.
/// </summary>
public enum Suit
{
    Spades = 0,
    Hearts = 1,
    Diamonds = 2,
    Clubs = 3,
}
