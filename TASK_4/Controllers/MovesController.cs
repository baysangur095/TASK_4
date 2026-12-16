using Microsoft.AspNetCore.Mvc;
using TASK_4.Services;
using TASK_4.Models;

namespace TASK_4.Controllers

{
    [ApiController]
    [Route("api/[controller]")]
    public class MovesController : ControllerBase
    {
        private readonly MoveService _moveService;

        public MovesController(MoveService moveService)
        {
            _moveService = moveService;
        }

        [HttpGet]
        public ActionResult<List<Move>> GetAllMoves()
        {
            return Ok(_moveService.GetAllMoves());
        }

        [HttpPost]
        public ActionResult<string> AddMove([FromBody] AddMovesRequest request)
        {
            string result = _moveService.AddMove(request.Id);
            return Ok(result);
        }

        [HttpPut("{id:int}")]
        public ActionResult<string> ChangeMove([FromRoute] int id, [FromBody] ChangeMoveDto request)
        {
            string result = _moveService.ChangeMoveName(id, request.name);
            return Ok(result);
        }

        [HttpDelete("{id}")]
        public IActionResult DeleteMove([FromRoute] int id)
        {
            string result = _moveService.DeleteMove(id);
            return Ok(result);
        }


        [HttpPut("order")]
        public IActionResult ChangeMoveOrder([FromBody] List<int> moveIds)
        {
            string result = _moveService.ChangeMoveOrder(moveIds);

            if (result != "Порядок ходов изменён")
                return BadRequest(result);

            return Ok(result);
        }

        [HttpPut("settings")]
        public IActionResult SaveMoves([FromBody] List<Move> moves)
        {
            string result = _moveService.SaveMoves(moves);

            if (result != "Настройки успешно сохранены!")
            {
                return BadRequest(result);
            }

            return Ok(result);
        }

        [HttpGet("generate-name")]
        public ActionResult<string> GenerateMoveName()
        {
            return Ok(_moveService.GenerateRandomMoveName());
        }


    }
}
