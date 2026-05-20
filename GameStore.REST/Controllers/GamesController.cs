using Microsoft.AspNetCore.Mvc;
using GameStore.Common.Models;

namespace GameStore.REST.Controllers
{
    [ApiController]
    [Route("api/[controller]")]
    public class GamesController : ControllerBase
    {
        private static List<Game> games = new List<Game>()
        {
            new Game("Minecraft", 29.99, "Sandbox", "Mojang", 2011),
            new Game("Call of Duty", 59.99, "Shooter", "Activision", 2023)
        };

        [HttpGet]
        public IActionResult GetGames()
        {
            return Ok(games);
        }
    }
}