namespace Tjugoett;

// det här är en abstrakt basklass för deltagare vid spelbordet som har ett namn och en hand 

public abstract class Participant
{
    public string Name { get; }
    public Hand Hand { get; } = new();

    // konstruktorn tar emot ett namn som parameter och sätter det som deltagarens namn
    protected Participant(string name)
    {
        Name = name;
    }

    // här tar vi emot ett kort och lägger det på deltagarens hand
    // Metoden används av både spelare och givare när de får kort utdelade
    public void ReceiveCard(Card card)
    {
        Hand.AddCard(card);
    }

    // här rensar vi deltagarens hand inför en ny runda, så att inga kort från föregående runda finns kvar 
    public void ClearHand()
    {
        Hand.Clear();
    }
}