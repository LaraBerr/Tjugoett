using System.Text;

namespace Tjugoett;

// Programmets startpunkt
internal class Program
{
    private static void Main(string[] args)
    {
        // Säkerställer att svenska tecken (å, ä, ö) visas korrekt i konsolen
        Console.OutputEncoding = Encoding.UTF8;
        Console.InputEncoding = Encoding.UTF8;

        Game game = new();
        game.Run();
    }
}

