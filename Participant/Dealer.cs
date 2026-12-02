namespace Tjugoett;

// Representerar givaren som följer en fast regel i stället för egna val
// Givaren ärver från basklassen Participant och har samma egenskaper som en spelare, men med en fast strategi för att köpa eller stanna
public class Dealer : Participant
{
    public Dealer() : base("Givaren")
    {
    }

    // Returnerar givarens första kort som visas öppet under spelarnas turer
    // Detta används för att visa givarens uppkort under spelarnas turer
    public Card? UpCard => Hand.Cards.Count > 0 ? Hand.Cards[0] : null;

    // Returnerar givarens andra kort (hålkortet) som hålls dolt tills givarens tur
    // Detta används för att visa givarens hålkort tills dess tur kommer
    public Card? HoleCard => Hand.Cards.Count > 1 ? Hand.Cards[1] : null;

    // Givaren måste köpa kort på 16 eller lägre och stanna på 17 eller högre
    // Detta används för att avgöra om givaren ska köpa kort eller stanna
    public bool ShouldHit()
    {
        return Hand.GetValue() <= 16;
    }
}