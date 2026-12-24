using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Authorization;
using Chess.Application.Services.GameService;
using Chess.Domain.Responses;

namespace ChessAPI.Controllers
{
    [ApiController]
    [Route("api/[controller]")]
    public class historyController : ControllerBase
    {

        private StatisticsService stat = new StatisticsService();

        /// <response code="200">Showing the history</response>
        /// <response code="401">Player was not authorized․ Missing access token.</response>
       
        [HttpGet]
        [ProducesResponseType(typeof(List<MatchHistoryResponse>), StatusCodes.Status200OK)]
        [ProducesResponseType(StatusCodes.Status401Unauthorized)]
        [ProducesResponseType(StatusCodes.Status500InternalServerError)]
        public IActionResult ShowHistory()
        {
            //throw new Exception("Test Exception");
            var history = stat.ShowHistory();

            return Ok(history);
        }

        /// <response code="200">Showing the leaderboard.</response>
        /// <response code="401">Player was not authorized․ Missing access token.</response>
        [Authorize]
        [HttpGet("leaderboard")]
        [ProducesResponseType(typeof(List<LeaderboardResponse>), StatusCodes.Status200OK)]
        [ProducesResponseType(StatusCodes.Status401Unauthorized)]
        [ProducesResponseType(StatusCodes.Status500InternalServerError)]
        public IActionResult ShowLeaderBoard()
        {
            var leaderboard = stat.ShowLeaderBoard();

            return Ok(leaderboard);
        }
    }
}
