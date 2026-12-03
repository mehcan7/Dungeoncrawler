namespace Game.Api.Models;

public class StartGameRequest
{
    public required string PlayerName { get; set; }
}

public class GameResponse
{
    public int Id { get; set; }
    public string CurrentLocation { get; set; } = "";
    public string Message { get; set; } = "";
}