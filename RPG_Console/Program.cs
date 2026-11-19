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
            Console.WriteLine("Tot ziens!");
            bezig = false; // hierdoor stopt de while-lus
            break;

        default:
            // Alles wat geen 1 of 2 is, bijvoorbeeld "banaan" of een lege regel.
            Console.WriteLine("Onbekende keuze. Kies 1 of 2.");
            break;
    }

    Console.WriteLine();
}

static void ToonMenu()
{
    Console.WriteLine("=== Dungeon Crawler ===");
    Console.WriteLine("1. Nieuw spel");
    Console.WriteLine("2. Afsluiten");
    Console.Write("Maak een keuze: ");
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
