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
}

// DTO: de gegevens die de API als JSON terugstuurt.
public record GameInfoDto(string Title, string Description, int Levels);
