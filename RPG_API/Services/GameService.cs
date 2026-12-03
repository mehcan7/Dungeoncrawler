using Game.Api.Models;

namespace Game.Api.Services;

// De service bevat de spelinformatie. De controller vraagt die hier op.
public class GameService
{
    public GameInfoDto GetInfo()

    {
        return new GameInfoDto(
            "Dungeon Crawler",
            "Verken de dungeon, versla monsters en zoek de uitgang.",
            5);
    }

    // Start een nieuw spel. Deze week nog zonder database: een tijdelijk resultaat.
    public Task<GameResponse> StartAsync(StartGameRequest request)
    {
        // Spelregel: een speler moet een naam hebben.
        if (string.IsNullOrWhiteSpace(request.PlayerName))
        {
            return Task.FromResult(new GameResponse
            {
                Id = 0, // 0 betekent: er is geen spel gestart
                Message = "De naam van de speler mag niet leeg zijn."
            });
        }

        // Tijdelijk resultaat. Task.FromResult verpakt het als Task, zonder te wachten.
        return Task.FromResult(new GameResponse
        {
            Id = 1,
            CurrentLocation = "De ingang van de dungeon",
            Message = $"Welkom, {request.PlayerName.Trim()}! Je avontuur begint nu."
        });
    }
}

// DTO: de gegevens die de API als JSON terugstuurt.
public record GameInfoDto(string Title, string Description, int Levels);
