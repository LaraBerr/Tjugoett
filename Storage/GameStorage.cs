using System.Text.Json;

namespace Tjugoett;

// Ansvarar för att spara och läsa in spelare och deras resultat till en JSON-fil
public class GameStorage
{
    private readonly string _filePath;

    public GameStorage(string filePath = "spelare_statistik.json")
    {
        _filePath = filePath;
    }

    // Hjälpklass för serialisering av spelardata
    private class PlayerRecord
    {
        public string Name { get; set; } = string.Empty;
        public int Wins { get; set; }
        public int Losses { get; set; }
        public int Pushes { get; set; }
    }

    // Läser in tidigare sparade spelare från fil och returnerar en tom lista om filen saknas
    public List<Player> LoadPlayers()
    {
        try
        {
            if (!File.Exists(_filePath))
            {
                return new List<Player>();
            }

            string json = File.ReadAllText(_filePath);
            List<PlayerRecord>? records = JsonSerializer.Deserialize<List<PlayerRecord>>(json);

            if (records == null)
            {
                return new List<Player>();
            }

            return records
                .Select(r => new Player(r.Name, r.Wins, r.Losses, r.Pushes))
                .ToList();
        }
        catch
        {
            // Returnerar en tom lista så att programmet inte kraschar vid trasig fil
            return new List<Player>();
        }
    }

    // Sparar alla spelares nuvarande statistik till fil

    public void SavePlayers(IEnumerable<Player> allPlayers)
    {
        List<PlayerRecord> records = allPlayers
            .Select(p => new PlayerRecord
            {
                Name = p.Name,
                Wins = p.Wins,
                Losses = p.Losses,
                Pushes = p.Pushes
            })
            .ToList();

        JsonSerializerOptions options = new() { WriteIndented = true };
        string json = JsonSerializer.Serialize(records, options);
        File.WriteAllText(_filePath, json);

    }
}