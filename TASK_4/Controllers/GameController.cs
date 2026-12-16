using Microsoft.AspNetCore.Mvc;
using TASK_4.Models;
using TASK_4.Services;


namespace TASK_4.Controllers
{
    [ApiController]
    [Route("api/[controller]")]
    public class GameController : Controller
    {
        private readonly GameService _gameService;

        public GameController(GameService gameService)
        {
            _gameService = gameService;
        }


        [HttpPost("start")]
        public IActionResult StartGame()
        {
            GameRound round = _gameService.CreateRound();

            return Ok(new
            {
                round.Id,
                round.Hmac
            });
        }



        [HttpPost("finish")]
        public IActionResult FinishGame([FromBody] FinishGameRequest request)
        {
            GameRound? round = _gameService.GetRound(request.RoundId);

            if (round == null)
                return NotFound("Раунд не найден");

            string result = _gameService.FinishRound(
                request.RoundId,
                request.PlayerMoveId
            );

            return Ok(new
            {
                Result = result,
                ComputerMove = round.ComputerMove.Name,
                SecretKey = Convert.ToHexString(round.SecretKey)
            });
        }


        [HttpGet("/")]
        public IActionResult Index()
        {
            return View();
        }


    }
}
