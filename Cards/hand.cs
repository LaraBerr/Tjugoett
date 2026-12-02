namespace Tjugoett;

// Representerar en samling kort på hand och beräknar handens värde enligt reglerna
public class Hand
{
    private readonly List<Card> _cards = new();

    // Ger skrivskyddad åtkomst till korten på handen
    // Detta används för att visa korten på handen utan att kunna ändra dem
    public IReadOnlyList<Card> Cards => _cards.AsReadOnly();

    // Lägger till ett kort på handen
    // Detta används när spelare eller givare får kort utdelade
    public void AddCard(Card card)
    {
        _cards.Add(card);
    }

    // här tömmer handen inför en ny runda
    public void Clear()
    {
        _cards.Clear();
    }

    // Beräknar handens bästa värde och justerar ess från 11 till 1 vid behov
    // Detta används för att avgöra handens totala poängvärde i spelhanteraren
    public int GetValue()
    {
        int total = 0;
        int aceCount = 0;

        foreach (Card card in _cards)
        {
            total += card.GetBaseValue();
            if (card.Rank == Rank.Ace)
            {
                aceCount++;
            }
        }

        // Om summan överstiger 21 sänks värdet på ess från 11 till 1 ett i taget
        // Detta används för att undvika att gå över 21 och förlora automatiskt
        while (total > 21 && aceCount > 0)
        {
            total -= 10;
            aceCount--;
        }

        return total;
    }

    // Returnerar true om handen är mjuk (minst ett ess räknas fortfarande som 11)
    // Detta används för att avgöra om givaren ska köpa kort eller stanna 
    // En mjuk hand kan ändra sitt värde beroende på om esset räknas som 11 eller 1
    public bool IsSoft()
    {
        int total = 0;
        int aceCount = 0;

        foreach (Card card in _cards)
        {
            total += card.GetBaseValue();
            if (card.Rank == Rank.Ace)
            {
                aceCount++;
            }
        }

        while (total > 21 && aceCount > 0)
        {
            total -= 10;
            aceCount--;
        }

        return aceCount > 0 && total <= 21;
    }

    // Returnerar true om handens värde överstiger 21
    // Detta används för att avgöra om spelaren eller givaren har förlorat automatiskt
    public bool IsBust()
    {
        return GetValue() > 21;
    }

    // Returnerar true vid naturlig tjugoett (21 på exakt två kort)
    // Detta används för att avgöra om spelaren eller givaren har vunnit automatiskt
    public bool IsNaturalBlackjack()
    {
        return _cards.Count == 2 && GetValue() == 21;
    }
}