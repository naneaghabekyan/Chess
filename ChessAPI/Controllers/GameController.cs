using Microsoft.AspNetCore.Mvc;
using Chess;
using Models;
using Microsoft.AspNetCore.Authorization;

namespace ChessAPI.Controllers
{
    [ApiController]
    [Route("api/[controller]")]
    public class gameController : ControllerBase
    {

        private readonly GameService game;
        public gameController(GameService game)
        {
            this.game = game;
        }



        [Authorize]
        [HttpPost("match/find")]
        [ProducesResponseType(StatusCodes.Status200OK)]
        [ProducesResponseType(StatusCodes.Status400BadRequest)]
        [ProducesResponseType(StatusCodes.Status404NotFound)]
        [ProducesResponseType(StatusCodes.Status401Unauthorized)]
        [ProducesResponseType(StatusCodes.Status500InternalServerError)]
        public IActionResult FindMatch(string type)
        {
            try
            {
                var temp = User.FindFirst("id")?.Value;

                if (!int.TryParse(temp, out int id))
                    return Unauthorized();

                Match match = game.JoinMatch(id, type);

                return Ok(match);
            }
            catch (PlayerNotFoundException ex)
            {
                return NotFound(ex.Message);
            }
            catch(IncorrectMatchTypeException ex)
            {
                return BadRequest(ex.Message);
            }

        }


        [Authorize]
        [HttpPost("match/{matchid}/start")]
        [ProducesResponseType(StatusCodes.Status200OK)]
        [ProducesResponseType(StatusCodes.Status400BadRequest)]
        [ProducesResponseType(StatusCodes.Status401Unauthorized)]
        [ProducesResponseType(StatusCodes.Status500InternalServerError)]
        public IActionResult StartMatch(int matchid)
        {
            try
            {
                Match match = game.StartMatch(matchid);

                return Ok(match);
            }
            catch(IncorrectMatchIdException ex)
            {
                return BadRequest(ex.Message);
            }
           
        }


        [Authorize]
        [HttpPost("match/{matchid}/move")]
        [ProducesResponseType(StatusCodes.Status200OK)]
        [ProducesResponseType(StatusCodes.Status400BadRequest)]
        [ProducesResponseType(StatusCodes.Status401Unauthorized)]
        [ProducesResponseType(StatusCodes.Status500InternalServerError)]
        public IActionResult MakeMove(int matchid, [FromBody] string position)
        {
            bool result = game.MakeMove(matchid, position);

            if (!result)
            {
                return BadRequest("Invalid move!");
            }

            return Ok("Move accepted!");
        }


        [Authorize]
        [HttpGet("match/{matchid}/end")]
        [ProducesResponseType(StatusCodes.Status200OK)]
        [ProducesResponseType(StatusCodes.Status400BadRequest)]
        [ProducesResponseType(StatusCodes.Status401Unauthorized)]
        [ProducesResponseType(StatusCodes.Status500InternalServerError)]
        public IActionResult CheckGameIsOver(int matchid) 
        {
            try
            {
                bool result = game.GameIsOver(matchid);

                if (result)
                {
                    return Ok("The game is over. This is checkmate!");
                }

                return Ok("Continue");
            }
            catch (IncorrectMatchIdException ex)
            {
                return BadRequest(ex.Message);
            }

        }

    }
}
