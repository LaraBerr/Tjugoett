namespace Tjugoett;

// här arrangerar vi all väljning och visning av spelinformation i konsolen, inklusive menyer, spelarens drag, kortgrafik och resultat
// Klassen använder CardRenderer för att skapa ASCII-grafik för korten och ansvarar för att visa spelinformation på ett tydligt sätt , så jag har updaterad consoleui.cs efter jag har lagt till CardRenderer.cs och uppdaterat metoderna för att visa korten med grafiken istället för textrepresentationen
public class ConsoleUi
{
    private readonly CardRenderer _cardRenderer = new();

    // det här är spelmenyn som visas när programmet startar, med alternativ för att starta spel, visa statistik eller avsluta man kan välja ett alternativ genom att skriva in siffran 1, 2 eller 3
    public int ShowMainMenu()
    {
        Console.WriteLine("\n=== TJUGOETT ===");
        Console.WriteLine("1. Starta spel");
        Console.WriteLine("2. Visa sparad statistik");
        Console.WriteLine("3. Avsluta");

        return ReadIntInRange("Välj ett alternativ (1-3): ", 1, 3);
    }

    // här frågar vi efter antalet spelare och deras namn, med validering för tomma namn och dubbletter
    public List<string> AskForPlayerNames()
    {
        int count = ReadIntInRange("\nHur många spelare ska spela? (1-5): ", 1, 5);
        List<string> names = new();

        for (int i = 1; i <= count; i++)
        {
            while (true)
            {
                Console.Write($"Ange namn för spelare {i}: ");
                string? input = Console.ReadLine()?.Trim();

                if (string.IsNullOrWhiteSpace(input))
                {
                    Console.WriteLine("Namnet får inte vara tomt. Försök igen.");
                    continue;
                }

                if (names.Any(n => n.Equals(input, StringComparison.OrdinalIgnoreCase)))
                {
                    Console.WriteLine("Det namnet används redan i denna omgång. Välj ett annat.");
                    continue;
                }

                names.Add(input);
                break;
            }
        }

        return names;
    }

    // Visar att kortleken har blandats om
    public void ShowDeckReshuffled()
    {
        Console.WriteLine("\n[Färre än 15 kort kvar – en ny kortlek har blandats fram.]");
    }

    // Visar startläget efter utdelning med givarens öppna kort och dolda hålkort bredvid varandra
    public void ShowInitialTable(List<Player> players, Dealer dealer)
    {
        Console.WriteLine("\n--- NY RUNDA ---");
        Console.WriteLine("Givaren:");

        if (dealer.UpCard != null)
        {
            List<(string[] Lines, bool IsRed, bool IsFaceDown)> dealerCards = new()
            {
                (_cardRenderer.RenderCard(dealer.UpCard), IsRedSuit(dealer.UpCard.Suit), false),
                (_cardRenderer.RenderCardBack(), false, true)
            };
            PrintCardsSideBySide(dealerCards);
        }

        Console.WriteLine();

        foreach (Player player in players)
        {
            ShowHand(player);
        }
    }

    // Visar en deltagares hand med kortgrafik bredvid varandra samt poängsumma
    public void ShowHand(Participant participant)
    {
        int value = participant.Hand.GetValue();
        string handType = participant.Hand.IsSoft() ? " (mjuk)" : "";

        Console.Write($"{participant.Name} - Poäng: {value}{handType}");

        if (participant.Hand.IsNaturalBlackjack())
        {
            Console.Write(" - Naturlig tjugoett!");
        }
        else if (participant.Hand.IsBust())
        {
            Console.Write(" - Spräckt!");
        }

        Console.WriteLine();

        List<(string[] Lines, bool IsRed, bool IsFaceDown)> renderedCards = participant.Hand.Cards
            .Select(card => (_cardRenderer.RenderCard(card), IsRedSuit(card.Suit), false))
            .ToList();

        PrintCardsSideBySide(renderedCards);
    }

    // Frågar spelaren om hen vill köpa ett kort eller stanna
    public Move AskPlayerMove(Player player)
    {
        while (true)
        {
            Console.Write($"\n{player.Name}, vill du (K)öpa eller (S)tanna? ");
            string? input = Console.ReadLine()?.Trim().ToUpperInvariant();
            // här tolkar vi spelarens inmatning och returnerar motsvarande Move, med validering för ogiltiga val
            if (input is "K" or "KÖPA")
            {
                return Move.Hit;
            }

            if (input is "S" or "STANNA")
            {
                return Move.Stand;
            }

            Console.WriteLine("Ogiltigt val. Skriv K för att köpa eller S för att stanna.");
        }
    }

    // Visar att deltagaren dragit ett nytt kort 
    // Detta används för att visa spelaren eller givarens drag under spelets gång
    public void ShowCardDrawn(string participantName, Card card)
    {
        Console.WriteLine($"\n{participantName} drar: {card}");
    }

    // här visar man att spelaren har naturlig tjugoett och står över sin tur
    public void ShowNaturalBlackjackTurn(Player player)
    {
        Console.WriteLine($"\n{player.Name} har naturlig tjugoett och stannar automatiskt!");
    }

    // här visar man givarens hålkort när givarens tur börjar
    public void ShowDealerReveal(Dealer dealer)
    {
        Console.WriteLine("\n--- GIVARENS TUR ---");
        Console.WriteLine($"Givaren vänder sitt hålkort: {dealer.HoleCard}");
        ShowHand(dealer);
    }

    // Visar rundans resultat för varje spelare
    public void ShowRoundResults(List<(Player Player, Outcome Outcome)> results)
    {
        Console.WriteLine("\n--- RESULTAT ---");
        foreach (var (player, outcome) in results)
        {
            string message = outcome switch
            {
                Outcome.Blackjack => "Naturlig tjugoett! Vinst!",
                Outcome.Win => "Vinst!",
                Outcome.Lose => "Förlust.",
                Outcome.Push => "Lika.",
                _ => ""
            };

            Console.WriteLine($"{player.Name} ({player.Hand.GetValue()} poäng): {message}");
        }
    }

    // Frågar om spelarna vill spela en runda till
    public bool AskPlayAnotherRound()
    {
        while (true)
        {
            Console.Write("\nVill ni spela en runda till? (J/N): ");
            string? input = Console.ReadLine()?.Trim().ToUpperInvariant();

            if (input is "J" or "JA")
            {
                return true;
            }

            if (input is "N" or "NEJ")
            {
                return false;
            }

            Console.WriteLine("Ogiltigt svar. Skriv J för ja eller N för nej.");
        }
    }

    // Visar sparad statistik för alla spelare
    public void ShowStatistics(List<Player> players)
    {
        Console.WriteLine("\n--- SPARAD STATISTIK ---");
        if (players.Count == 0)
        {
            Console.WriteLine("Ingen statistik har sparats ännu.");
            return;
        }

        foreach (Player player in players)
        {
            Console.WriteLine(
                $"{player.Name}: Vinster = {player.Wins}, Förluster = {player.Losses}, Lika = {player.Pushes}");
        }
    }

    // Visar ett allmänt informationsmeddelande
    public void ShowMessage(string message)
    {
        Console.WriteLine(message);
    }

    // Flätar ihop kortens textrader så att alla kort i handen ritas ut bredvid varandra
    // Hjärter och ruter skrivs ut i rött, medan klöver och spader skrivs ut i svart
    private void PrintCardsSideBySide(List<(string[] Lines, bool IsRed, bool IsFaceDown)> cards)
    {
        if (cards.Count == 0)
        {
            return;
        }

        int lineCount = cards[0].Lines.Length;

        for (int row = 0; row < lineCount; row++)
        {
            for (int cardIndex = 0; cardIndex < cards.Count; cardIndex++)
            {
                var (lines, isRed, isFaceDown) = cards[cardIndex];

                Console.BackgroundColor = ConsoleColor.White;
                if (isFaceDown)
                {
                    Console.ForegroundColor = ConsoleColor.DarkBlue;
                }
                else
                {
                    Console.ForegroundColor = isRed ? ConsoleColor.Red : ConsoleColor.Black;
                }

                Console.Write(lines[row]);
                Console.ResetColor();

                if (cardIndex < cards.Count - 1)
                {
                    Console.Write("  ");
                }
            }

            Console.WriteLine();
        }
    }

    // Returnerar true om kortets färg ska visas i rött (hjärter eller ruter)
    private bool IsRedSuit(Suit suit)
    {
        return suit is Suit.Hjarter or Suit.Ruter;
    }

    // Hjälpmetod för säker inläsning av heltal inom ett intervall
    private int ReadIntInRange(string prompt, int min, int max)
    {
        while (true)
        {
            Console.Write(prompt);
            string? input = Console.ReadLine();

            if (int.TryParse(input, out int number) && number >= min && number <= max)
            {
                return number;
            }

            Console.WriteLine($"Ogiltig inmatning. Ange ett heltal mellan {min} och {max}.");
        }
    }
}