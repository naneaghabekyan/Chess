using Microsoft.AspNetCore.Mvc;
using Models;
using Microsoft.AspNetCore.Authorization;
using Chess.Application.Services.GameService;
using Chess.Application.Exceptions;
using Chess.Application.GameLogic;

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


        /// <response code="200">Trying to find a match.</response>
        /// <response code="400">Incorrect match type.</response>
        /// <response code="404">Player was not found.</response>
        /// <response code="401">Player was not authorized․ Missing access token.</response>
        [Authorize]
        [HttpPost("match/find")]
        [ProducesResponseType(typeof(MatchResponse),StatusCodes.Status200OK)]
        [ProducesResponseType(typeof(string), StatusCodes.Status400BadRequest)]
        [ProducesResponseType(typeof(string), StatusCodes.Status404NotFound)]
        [ProducesResponseType(StatusCodes.Status401Unauthorized)]
        [ProducesResponseType(StatusCodes.Status500InternalServerError)]
        public IActionResult FindMatch(string type)
        {
            try
            {
                int id = int.Parse(User.FindFirst("id")?.Value);
               
                Match match = game.JoinMatch(id, type);

                if (match == null)
                    return Ok("Wait for a second player");

                return Ok(new MatchResponse
                {
                    MatchID = match.ID,
                    MatchType = type,
                    Player1 = match.Player1.Nickname,
                    Player2 = match.Player2.Nickname
                });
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

        /// <response code="200">List of new messages.</response>
        /// <response code="401">Player was not authorized․ Missing access token.</response>
        [Authorize]
        [HttpGet("notifications")]
        [ProducesResponseType(typeof(List<string>), StatusCodes.Status200OK)]
        [ProducesResponseType(StatusCodes.Status401Unauthorized)]
        public IActionResult GetNotifications()
        {
            int id = int.Parse(User.FindFirst("id")?.Value);

            List<string> messages = game.GetMessages(id);

            return Ok(messages);
        }

        /// <response code="200">The match started successful.</response>
        /// <response code="400">Incorrect match id.</response>
        /// <response code="401">Player was not authorized․ Missing access token.</response>
        [Authorize]
        [HttpPost("match/{matchid}/start")]
        [ProducesResponseType(typeof(MatchResponse), StatusCodes.Status200OK)]
        [ProducesResponseType(typeof(string), StatusCodes.Status400BadRequest)]
        [ProducesResponseType(StatusCodes.Status401Unauthorized)]
        [ProducesResponseType(StatusCodes.Status500InternalServerError)]
        public IActionResult StartMatch(int matchid)
        {
            try
            {
                Match match = game.StartMatch(matchid);

                return Ok(new MatchResponse
                {
                    MatchID = match.ID,
                    Player1 = match.Player1.Nickname,
                    Player2 = match.Player2.Nickname
                });
            }
            catch(IncorrectMatchIdException ex)
            {
                return BadRequest(ex.Message);
            }
           
        }

        /// <response code="200">Correct move.</response>
        /// <response code="400">Incorrect match id or move.</response>
        /// <response code="401">Player was not authorized․ Missing access token.</response>
        [Authorize]
        [HttpPost("match/{matchid}/move")]
        [ProducesResponseType(typeof(string), StatusCodes.Status200OK)]
        [ProducesResponseType(typeof(string), StatusCodes.Status400BadRequest)]
        [ProducesResponseType(StatusCodes.Status401Unauthorized)]
        [ProducesResponseType(StatusCodes.Status500InternalServerError)]
        public IActionResult MakeMove(int matchid, [FromBody] string position)
        {
            try
            {
                game.MakeMove(matchid, position);

                return Ok("Move accepted!");
            }
            catch (IncorrectMatchIdException ex)
            {
                return BadRequest(ex.Message);
            }
            catch (InvalidMoveException ex)
            {
                return BadRequest(ex.Message);
            }
        }


        /// <response code="200">Game is over, otherwise continue.</response>
        /// <response code="400">Incorrect match id.</response>
        /// <response code="401">Player was not authorized․ Missing access token.</response>
        [Authorize]
        [HttpGet("match/{matchid}/end")]
        [ProducesResponseType(typeof(string), StatusCodes.Status200OK)]
        [ProducesResponseType(typeof(string), StatusCodes.Status400BadRequest)]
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
