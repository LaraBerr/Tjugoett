namespace Tjugoett;

// Hanterar en kortlek med 52 kort, blandning och utdelning 

public class Deck
{
    // En gemensam Random-instans delas för att undvika identiska blandningar

    private static readonly Random _random = new();
    private readonly List<Card> _cards = new();

    // Anger hur många kort som finns kvar i kortleken

    public int RemainingCards => _cards.Count;

    // Skapar en ny kortlek och blandar den

    public Deck()
    {
        ResetAndShuffle();
    }

    // Bygger upp en ny kortlek med 52 kort och blandar den
    public void ResetAndShuffle()
    {
        _cards.Clear();

        foreach (Suit suit in Enum.GetValues<Suit>())
        {
            foreach (Rank rank in Enum.GetValues<Rank>())
            {
                _cards.Add(new Card(suit, rank));
            }
        }

        Shuffle();
    }

    // Blandar kortleken baklänges med Fisher-Yates-algoritmen
    public void Shuffle()
    {
        for (int i = _cards.Count - 1; i > 0; i--)
        {
            int randomIndex = _random.Next(i + 1);
            Card temp = _cards[i];
            _cards[i] = _cards[randomIndex];
            _cards[randomIndex] = temp;
        }
    }

    // Drar och tar bort det översta kortet ur kortleken
    // Om kortleken är tom skapas en ny blandad kortlek automatiskt
    // Detta används av både spelare och givare när de får kort utdelade
    public Card Draw()
    {
        // Säkerhetsåtgärd om leken mot förmodan skulle ta slut mitt i en runda
        if (_cards.Count == 0)
        {
            ResetAndShuffle();
        }

        int lastIndex = _cards.Count - 1;
        Card drawnCard = _cards[lastIndex];
        _cards.RemoveAt(lastIndex);
        return drawnCard;
    }

}