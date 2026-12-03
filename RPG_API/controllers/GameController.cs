using Game.Api.Models;
using Game.Api.Services;
using Microsoft.AspNetCore.Mvc;

namespace Game.Api.Controllers;

[ApiController]
[Route("api/[controller]")]
public class GameController : ControllerBase
{
    private readonly GameService _gameService;

    // Constructor injection: ASP.NET Core geeft de geregistreerde service hier mee.
    public GameController(GameService gameService)
    {
        _gameService = gameService;
    }

    [HttpGet("status")]
    public IActionResult Status()
    {
        return Ok(new { message = "API werkt" });
    }

    [HttpGet("info")]
    public IActionResult Info()
    {
        return Ok(_gameService.GetInfo());
    }

    // POST /api/game: de JSON-body wordt automatisch een StartGameRequest.
    [HttpPost]
    public async Task<ActionResult<GameResponse>> Start(StartGameRequest request)
    {
        var game = await _gameService.StartAsync(request);
        return Ok(game);
    }
}
