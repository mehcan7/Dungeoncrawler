using System.Net.Http.Json;

// De HttpClient verstuurt verzoeken naar de API (de server).
using var client = new HttpClient
{
    BaseAddress = new Uri("http://localhost:5257")
};

// GET /api/game/status, en wacht (await) op het antwoord.
var status = await client.GetFromJsonAsync<StatusDto>("/api/game/status");
Console.WriteLine(status?.Message);

// Zolang "bezig" waar is, blijft het menu terugkomen.
bool bezig = true;

while (bezig)
{
    ToonMenu();

    // ReadLine leest wat de gebruiker typt. Het kan null zijn, vandaar string?
    string? keuze = Console.ReadLine();

    switch (keuze)
    {
        case "1":
            NieuwSpel();
            break;

        case "2":
            await ToonSpelInfo(client);
            break;

        case "3":
            Console.WriteLine("Tot ziens!");
            bezig = false; // hierdoor stopt de while-lus
            break;

        default:
            // Alles wat geen 1, 2 of 3 is, bijvoorbeeld "banaan" of een lege regel.
            Console.WriteLine("Onbekende keuze. Kies 1, 2 of 3.");
            break;
    }

    Console.WriteLine();
}

static void ToonMenu()
{
    Console.WriteLine("=== Dungeon Crawler ===");
    Console.WriteLine("1. Nieuw spel");
    Console.WriteLine("2. Spelinformatie");
    Console.WriteLine("3. Afsluiten");
    Console.Write("Maak een keuze: ");
}

// async Task, omdat we op het antwoord van de API wachten.
static async Task ToonSpelInfo(HttpClient client)
{
    var info = await client.GetFromJsonAsync<GameInfoDto>("/api/game/info");

    Console.WriteLine($"Titel: {info?.Title}");
    Console.WriteLine($"Omschrijving: {info?.Description}");
    Console.WriteLine($"Aantal levels: {info?.Levels}");
}

static void NieuwSpel()
{
    string? naam;

    // Blijf de naam vragen tot er echt iets is ingevuld.
    while (true)
    {
        Console.Write("Wat is je naam? ");
        naam = Console.ReadLine();

        // IsNullOrWhiteSpace is waar bij null, een lege tekst of alleen spaties.
        if (!string.IsNullOrWhiteSpace(naam))
        {
            break;
        }

        Console.WriteLine("Je naam mag niet leeg zijn. Probeer het opnieuw.");
    }

    Console.WriteLine($"Welkom in de dungeon, {naam.Trim()}! Je avontuur begint nu.");
}

// DTO: beschrijft welke gegevens uit de JSON komen. Moet onderaan staan.
public record StatusDto(string Message);
public record GameInfoDto(string Title, string Description, int Levels);
