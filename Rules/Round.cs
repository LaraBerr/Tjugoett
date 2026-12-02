namespace Tjugoett;

// Hanterar spellogiken för en enskild giv utan någon direkt konsolkommunikation
public class Round
{
    private readonly Deck _deck;
    private readonly List<Player> _players;
    private readonly Dealer _dealer;

    public Round(Deck deck, List<Player> players, Dealer dealer)
    {
        _deck = deck;
        _players = players;
        _dealer = dealer;
    }

    // Rensar händer och delar ut två startkort till varje spelare och givaren
    public void DealInitialCards()
    {
        _dealer.ClearHand();
        foreach (Player player in _players)
        {
            player.ClearHand();
        }

        // Delar ut kort ett i taget i två varv enligt spelreglerna
        for (int i = 0; i < 2; i++)
        {
            foreach (Player player in _players)
            {
                player.ReceiveCard(_deck.Draw());
            }
            _dealer.ReceiveCard(_deck.Draw());
        }
    }

    // Utför spelarens drag (köpa eller stanna) och returnerar det dragna kortet vid köp
    public Card? ExecutePlayerMove(Player player, Move move)
    {
        if (move == Move.Hit && !player.Hand.IsBust())
        {
            Card newCard = _deck.Draw();
            player.ReceiveCard(newCard);
            return newCard;
        }

        return null;
    }

    // Spelar givarens tur enligt regeln: köp till 16, stanna på 17 eller mer
    public List<Card> PlayDealerTurn()
    {
        List<Card> drawnCards = new();

        while (_dealer.ShouldHit())
        {
            Card newCard = _deck.Draw();
            _dealer.ReceiveCard(newCard);
            drawnCards.Add(newCard);
        }

        return drawnCards;
    }

    // Avgör utfallet för en specifik spelare mot givaren och uppdaterar statistiken
    public Outcome EvaluatePlayer(Player player)
    {
        bool playerBust = player.Hand.IsBust();
        bool dealerBust = _dealer.Hand.IsBust();
        bool playerNatural = player.Hand.IsNaturalBlackjack();
        bool dealerNatural = _dealer.Hand.IsNaturalBlackjack();
        int playerValue = player.Hand.GetValue();
        int dealerValue = _dealer.Hand.GetValue();

        Outcome outcome;

        if (playerBust)
        {
            // Spelaren förlorar alltid om handen spräcks, även om givaren också spräcker
            outcome = Outcome.Lose;
        }
        else if (playerNatural && dealerNatural)
        {
            // Naturlig tjugoett på båda sidor ger lika
            outcome = Outcome.Push;
        }
        else if (playerNatural)
        {
            // Naturlig tjugoett slår alla andra händer, inklusive 21 med tre eller fler kort 
            //
            outcome = Outcome.Blackjack;
        }
        else if (dealerNatural)
        {
            // Givarens naturliga tjugoett slår spelarens hand
            outcome = Outcome.Lose;
        }
        else if (dealerBust || playerValue > dealerValue)
        {
            // Spelaren vinner om givaren spräcker eller om spelaren har högre värde
            outcome = Outcome.Win;
        }
        // Om spelaren har lägre värde än givaren, förlorar spelaren
        else if (playerValue < dealerValue)
        {
            outcome = Outcome.Lose;
        }
        // Om spelaren och givaren har samma värde, blir det lika
        else
        {
            outcome = Outcome.Push;
        }
// här uppdaterar man spelarens statistik baserat på rundans utfall
        player.RecordOutcome(outcome);
        return outcome;
    }
}