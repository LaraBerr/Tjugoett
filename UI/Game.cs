namespace Tjugoett;

// Styr huvudmenyn, spelloopen och kopplingen mellan spelregler, gränssnitt och lagring
// Klassen Game ansvarar för att hantera spelets flöde, inklusive att starta nya spelsessioner, hantera spelarnas turer och spara statistik
public class Game
{
    private readonly ConsoleUi _ui;
    private readonly GameStorage _storage;
    private readonly Deck _deck;
    private readonly Dealer _dealer;
    private readonly List<Player> _savedPlayers;

    public Game()
    {
        _ui = new ConsoleUi();
        _storage = new GameStorage();
        _deck = new Deck();
        _dealer = new Dealer();
        _savedPlayers = _storage.LoadPlayers();
    }

    // Startar programmets huvudloop
    // Här hanteras huvudmenyn, spelomgångar och avslutning av spelet
    public void Run()
    {
        bool isRunning = true;

        while (isRunning)
        {
            int choice = _ui.ShowMainMenu();

            switch (choice)
            {
                case 1:
                    StartGameSession();
                    break;
                case 2:
                    _ui.ShowStatistics(_savedPlayers);
                    break;
                case 3:
                    isRunning = false;
                    _ui.ShowMessage("Spelet avslutas. Tack för att du spelade!");
                    break;
            }
        }
    }


    // Här hanteras spelarnas turer, givarens tur och resultatberäkning för varje runda
    private void StartGameSession()
    {
        List<string> playerNames = _ui.AskForPlayerNames();
        List<Player> activePlayers = GetOrCreatePlayers(playerNames);

        bool keepPlaying = true;

        while (keepPlaying)
        {
            // Kontrollerar om färre än 15 kort återstår innan ny giv startar
            if (_deck.RemainingCards < 15)
            {
                _deck.ResetAndShuffle();
                _ui.ShowDeckReshuffled();
            }

            Round round = new(_deck, activePlayers, _dealer);
            round.DealInitialCards();
            _ui.ShowInitialTable(activePlayers, _dealer);

            // Spelarnas turer i ordning
            foreach (Player player in activePlayers)
            {
                PlaySinglePlayerTurn(round, player);
            }

            // Givarens tur spelas alltid färdigt enligt spelets regler
            _ui.ShowDealerReveal(_dealer);
            List<Card> dealerDrawnCards = round.PlayDealerTurn();
            foreach (Card card in dealerDrawnCards)
            {
                _ui.ShowCardDrawn(_dealer.Name, card);
                _ui.ShowHand(_dealer);
            }

            // Avgör resultatet för varje spelare och sparar till fil
            List<(Player Player, Outcome Outcome)> results = new();
            foreach (Player player in activePlayers)
            {
                Outcome outcome = round.EvaluatePlayer(player);
                results.Add((player, outcome));
            }

            _ui.ShowRoundResults(results);
            _storage.SavePlayers(_savedPlayers);

            keepPlaying = _ui.AskPlayAnotherRound();
        }
    }

    // Hämtar befintliga spelare från sparad statistik eller skapar nya spelare
    private List<Player> GetOrCreatePlayers(List<string> names)
    {
        List<Player> sessionPlayers = new();

        foreach (string name in names)
        {
            Player? existing = _savedPlayers.FirstOrDefault(
                p => p.Name.Equals(name, StringComparison.OrdinalIgnoreCase));

            if (existing != null)
            {
                sessionPlayers.Add(existing);
            }
            else
            {
                Player newPlayer = new(name);
                _savedPlayers.Add(newPlayer);
                sessionPlayers.Add(newPlayer);
            }
        }

        return sessionPlayers;
    }

    // Kör en enskild spelares tur tills spelaren stannar eller spräcker
    private void PlaySinglePlayerTurn(Round round, Player player)
    {
        if (player.Hand.IsNaturalBlackjack())
        {
            _ui.ShowNaturalBlackjackTurn(player);
            return;
        }

        while (!player.Hand.IsBust())
        {
            Console.WriteLine();
            _ui.ShowHand(player);
            Move move = _ui.AskPlayerMove(player);

            if (move == Move.Stand)
            {
                break;
            }

            Card? drawn = round.ExecutePlayerMove(player, move);
            if (drawn != null)
            {
                _ui.ShowCardDrawn(player.Name, drawn);
                if (player.Hand.IsBust())
                {
                    _ui.ShowHand(player);
                }
            }
        }
    }
}