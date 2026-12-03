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
            await NieuwSpel(client);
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

// De console leest alleen de invoer en toont het resultaat.
// De spelregels (is de naam goed?) controleert de API.
static async Task NieuwSpel(HttpClient client)
{
    Console.Write("Wat is je naam? ");
    string playerName = Console.ReadLine() ?? "";

    // POST /api/game met de naam als JSON: { "playerName": "..." }
    using var response = await client.PostAsJsonAsync("/api/game", new { playerName });

    if (!response.IsSuccessStatusCode)
    {
        Console.WriteLine($"Starten mislukt. De API antwoordde met status {(int)response.StatusCode}.");
        return;
    }

    var game = await response.Content.ReadFromJsonAsync<GameResponse>();

    // Id 0 betekent: de API heeft geen spel gestart (bijvoorbeeld een lege naam).
    if (game is null || game.Id == 0)
    {
        Console.WriteLine($"Starten mislukt: {game?.Message}");
        return;
    }

    Console.WriteLine(game.Message);
    Console.WriteLine($"Spel #{game.Id} - je staat bij: {game.CurrentLocation}");
}

// DTO's: beschrijven welke gegevens uit de JSON komen. Moeten onderaan staan.
public record StatusDto(string Message);
public record GameInfoDto(string Title, string Description, int Levels);
public record GameResponse(int Id, string CurrentLocation, string Message);
