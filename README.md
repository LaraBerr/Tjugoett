# Tjugoett

Ett spelbart tjugoett (blackjack) i konsolen, för en till fem spelare mot en given. Skrivet i C# (.NET 10) som Kunskapskontroll 3 i kursen *Programmering och objektorienterad utveckling i C#* (MAI26).

## Starta programmet

```powershell
dotnet run
```

Välj "Spela" i huvudmenyn, skriv in namn på 1–5 spelare och spela. Resultat (vinster, förluster, lika) sparas i `spelare_statistik.json` och läses in vid nästa start.

## Vad programmet gör

- Delar ut två öppna kort till varje spelare och ett öppet + ett dolt kort (hålkort) till givaren.
- Spelarna väljer att köpa eller stanna i tur och ordning. Spräcker man förlorar man direkt.
- Givaren vänder hålkortet, köper till 16 och stannar på 17 eller mer (även mjuk 17).
- Varje spelare jämförs mot givaren: vinst, förlust eller lika.
- Korten ritas som riktiga spelkort i konsolen (tillval 1).

## Regler

Reglerna följer uppgiftsspecifikationen utan avvikelser:

- Ess räknas som 11 eller 1 beroende på vad som är bäst för handen (mjuk/hård hand).
- Naturlig tjugoett (21 på två kort) slår 21 på tre kort eller fler; naturlig mot naturlig ger lika.
- En spräckt spelare förlorar alltid, även om givaren också spräcker.
- Kortleken har 52 kort och blandas med Fisher–Yates. När färre än 15 kort är kvar blandas en ny lek inför nästa giv.

## Klasser – översikt

Klassdiagram: [klassdiagram.svg](klassdiagram.svg)

| Klass | Ansvar |
|---|---|
| `Suit`, `Rank`, `Move`, `Outcome` | Enum:ar |
| `Card` | Ett kort: färg och valör (inget fast värde, eftersom ess varierar) |
| `Deck` | Bygger, blandar och delar ut kort |
| `Hand` | Samling kort; räknar värde, mjuk hand, spräckt, naturlig tjugoett |
| `Participant` | Abstrakt basklass: namn och hand |
| `Player` | Spelare med sparad statistik |
| `Dealer` | Givare med fast regel (`ShouldHit`), uppkort och hålkort |
| `Round` | En giv: utdelning, spelardrag, givarens tur, avgörande |
| `Game` | Meny och spelloop; kopplar ihop UI, lagring och regler |
| `GameStorage` | Läser och skriver spelare till JSON-fil |
| `ConsoleUi` | All in- och utmatning |
| `CardRenderer` | Ritar kort som `string[]` (tillval 1) |

`Card`, `Deck`, `Hand`, `Participant`, `Player`, `Dealer` och `Round` innehåller ingen konsolkod.

## Vem har gjort vad

| Person | Tillval |
|---|---|
| Lara Berg | Tillval 1: Kortgrafik i konsolen (`CardRenderer`, `PrintCardsSideBySide` i `ConsoleUi`) |

Projektet är byggt individuellt (godkänt av läraren): Lara har skrivit både grundspelet och tillvalet.

## Kända brister

- `GameStorage` fångar alla fel och startar då med tom spelarlista, vilket kan dölja en trasig sparfil.
- Kortgrafiken kräver en terminal med UTF-8 och Unicode-teckensnitt; i vissa teckensnitt blir schackglyferna (♔♕♘) bredare än övriga tecken.
- Det finns inga automatiska tester.
- Ingen datorspelare, inga insatser och ingen delning/dubblering (ingår inte i grundversionen).
