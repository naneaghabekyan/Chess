using Microsoft.AspNetCore.Mvc;
using Chess;
using Microsoft.AspNetCore.Authorization;

namespace ChessAPI.Controllers
{
    [ApiController]
    [Route("api/[controller]")]
    public class historyController : ControllerBase
    {

        private StatisticsService stat = new StatisticsService();

        [Authorize]
        [HttpGet]
        [ProducesResponseType(StatusCodes.Status200OK)]
        [ProducesResponseType(StatusCodes.Status401Unauthorized)]
        [ProducesResponseType(StatusCodes.Status500InternalServerError)]
        public IActionResult ShowHistory()
        {
            var history = stat.ShowHistory();

            return Ok(history);
        }

        [Authorize]
        [HttpGet("leaderboard")]
        [ProducesResponseType(StatusCodes.Status200OK)]
        [ProducesResponseType(StatusCodes.Status401Unauthorized)]
        [ProducesResponseType(StatusCodes.Status500InternalServerError)]
        public IActionResult ShowLeaderBoard()
        {
            var leaderboard = stat.ShowLeaderBoard();

            return Ok(leaderboard);
        }
    }
}
