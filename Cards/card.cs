namespace Tjugoett;

// Representerar ett enskilt spelkort med färg och valör
// Kortet lagrar inget fast poängvärde eftersom essets värde beror på hela handen
// Kortets värde beräknas istället i Hand-klassen baserat på kortens kombination
public class Card
{
    public Suit Suit { get; }
    public Rank Rank { get; }

    public Card(Suit suit, Rank rank)
    {
        Suit = suit;
        Rank = rank;
    }

    // Returnerar kortets grundvärde där ess räknas som 11 och klädda kort som 10
    // Detta används för att beräkna handens totala poängvärde i Hand-klassen gl< v 
    public int GetBaseValue()
    {
        return Rank switch
        {
            Rank.Ace => 11,
            Rank.King or Rank.Queen or Rank.Jack => 10,
            _ => (int)Rank
        };
    }

    // Returnerar en läsbar svensk textrepresentation av kortet
    public override string ToString()
    {
        string suitName = Suit switch
        {
            Suit.Hjarter => "Hjärter",
            Suit.Ruter => "Ruter",
            Suit.Klover => "Klöver",
            Suit.Spader => "Spader",
            _ => ""
        };

        string rankName = Rank switch
        {
            Rank.Ace => "Ess",
            Rank.King => "Kung",
            Rank.Queen => "Dam",
            Rank.Jack => "Knekt",
            _ => ((int)Rank).ToString()
        };

        return $"{suitName} {rankName}";
    }
}