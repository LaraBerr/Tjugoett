namespace Tjugoett;

// Representerar en spelare och håller reda på spelarens sparade statistik

public class Player : Participant
{
    // Spelarens sparade statistik för antal vinster, förluster och oavgjorda rundor
    public int Wins { get; set; }
    public int Losses { get; set; }

    public int Pushes { get; set; }
    // Konstruktorn tar emot spelarens namn och valfria initiala värden för statistik


    // Detta används för att skapa en ny spelare med namn och initial statistik
    public Player(string name, int wins = 0, int losses = 0, int pushes = 0)
        : base(name)
    {
        Wins = wins;
        Losses = losses;
        Pushes = pushes;
    }

    // man uppdaterar spelarens statistik baserat på rundans utfall 
    //Om case Outcome.Win eller Outcome.Blackjack ökas Wins med 1
    //Om case Outcome.Lose ökas Losses med 1
    //Om case Outcome.Push ökas Pushes med 1
    public void RecordOutcome(Outcome outcome)
    {
        switch (outcome)
        {
            case Outcome.Win:
            case Outcome.Blackjack:
                Wins++;
                break;
            case Outcome.Lose:
                Losses++;
                break;
            case Outcome.Push:
                Pushes++;
                break;
        }
    }
}