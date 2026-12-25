using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Authorization;
using Chess.Application.Exceptions;
using Chess.Application.Interfaces;
using Chess.Domain.Responses;
using Chess.Domain.Requests;


namespace ChessAPI.Controllers
{
    [ApiController]
    [Route("api/game")]
    public class GameController : ControllerBase
    {

        private readonly IGameService _gameService;
        public GameController(IGameService game)
        {
            _gameService = game;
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
               
                var match = _gameService.JoinMatch(id, type);

                if (match == null)
                    return Ok("Wait for a second player");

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

        /// <response code="200">List of new messages.</response>
        /// <response code="401">Player was not authorized․ Missing access token.</response>
        [Authorize]
        [HttpGet("notifications")]
        [ProducesResponseType(typeof(List<string>), StatusCodes.Status200OK)]
        [ProducesResponseType(StatusCodes.Status401Unauthorized)]
        public IActionResult GetNotifications()
        {
            int id = int.Parse(User.FindFirst("id")?.Value);

            List<string> messages = _gameService.GetMessages(id);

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
                var match = _gameService.StartMatch(matchid);

                return Ok(match);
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
                _gameService.MakeMove(matchid, position);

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
                bool result = _gameService.GameIsOver(matchid);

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
