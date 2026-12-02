namespace Tjugoett;

// Klass för att skapa ASCII-grafik för spelkort som textrader (string[]) 
// Klassen innehåller ingen konsolhantering eller färgsättning utan bygger endast kortets form 
public class CardRenderer
{
    // Ritar framsidan av ett spelkort med ram, valör i två hörn och färgsymbol i mitten
    // Valören representeras med siffror för kort 2-10 och med Unicode-schackglyfer för klädda kort (knekt, dam, kung) och med "A" för ess
    public string[] RenderCard(Card card)
    {
        string rankText = GetRankSymbol(card.Rank);
        string suitSymbol = GetSuitSymbol(card.Suit);

        return new[]
        {
            "┌───────┐",
            $"│{rankText,-7}│",
            "│       │",
            $"│   {suitSymbol}   │",
            "│       │",
            $"│{rankText,7}│",
            "└───────┘"
        };
    }

    //  här ritas baksidan av ett dolt kort (används för givarens hålkort)  

    public string[] RenderCardBack()
    {

        return new[]
        {
            "┌───────┐",
            "│░░░░░░░│",
            "│░░░░░░░│",
            "│░░░░░░░│",
            "│░░░░░░░│",
            "│░░░░░░░│",
            "└───────┘"
        };
    }

    // här returnerar vi kortets valör eller Unicode-schackglyf för klädda kort
    private string GetRankSymbol(Rank rank)
    {
        return rank switch
        {
            Rank.Ace => "A",
            Rank.King => "♔",
            Rank.Queen => "♕",
            Rank.Jack => "♘",
            _ => ((int)rank).ToString()
        };
    }

    // Returnerar motsvarande Unicode-symbol för kortets färg (hjärter, ruter, klöver, spader)
    // Hjärtat och rutan visas i rött, medan klövern och spaden visas i svart 
    private string GetSuitSymbol(Suit suit)
    {
        return suit switch
        {
            Suit.Hjarter => "♥",
            Suit.Ruter => "♦",
            Suit.Klover => "♣",
            Suit.Spader => "♠",
            _ => "?"
        };
    }
}