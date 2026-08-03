using Poker.Kernel.Cards;

namespace Poker.Kernel.Tests.Cards;

public sealed class CardTests
{
    [Theory]
    [InlineData("As", Rank.Ace, Suit.Spades)]
    [InlineData("2h", Rank.Two, Suit.Hearts)]
    [InlineData("Td", Rank.Ten, Suit.Diamonds)]
    [InlineData("Kc", Rank.King, Suit.Clubs)]
    public void Parsing_a_card_yields_its_rank_and_suit(string text, Rank expectedRank, Suit expectedSuit)
    {
        Assert.True(Card.TryParse(text, out Card card));
        Assert.Equal(expectedRank, card.Rank);
        Assert.Equal(expectedSuit, card.Suit);
    }

    [Fact]
    public void Every_card_of_the_standard_deck_round_trips_through_its_text_form()
    {
        foreach (Rank rank in Enum.GetValues<Rank>())
        {
            foreach (Suit suit in Enum.GetValues<Suit>())
            {
                Card card = new(rank, suit);
                string text = card.ToString();

                Assert.True(Card.TryParse(text, out Card parsed), $"'{text}' should parse.");
                Assert.Equal(card, parsed);
            }
        }
    }

    [Fact]
    public void Cards_are_equal_by_rank_and_suit()
    {
        Assert.Equal(new Card(Rank.Ace, Suit.Spades), new Card(Rank.Ace, Suit.Spades));
        Assert.NotEqual(new Card(Rank.Ace, Suit.Spades), new Card(Rank.Ace, Suit.Hearts));
        Assert.NotEqual(new Card(Rank.Ace, Suit.Spades), new Card(Rank.King, Suit.Spades));
    }

    [Theory]
    [InlineData("")]
    [InlineData("A")]
    [InlineData("Ahh")]
    [InlineData("Xs")]
    [InlineData("1s")]
    [InlineData("Ax")]
    [InlineData("as")]
    [InlineData("AS")]
    [InlineData("A♠")]
    [InlineData(" As")]
    public void Malformed_card_text_is_rejected_without_throwing(string text)
    {
        Assert.False(Card.TryParse(text, out Card card));
        Assert.Equal(default, card);
    }

    [Fact]
    public void Null_card_text_is_rejected_without_throwing()
    {
        Assert.False(Card.TryParse(null, out _));
    }
}
