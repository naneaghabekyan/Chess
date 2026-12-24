using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Authorization;
using Chess.Application.Services.GameService;
using Chess.Domain.Responses;
using Chess.Application.Interfaces;

namespace ChessAPI.Controllers
{
    [ApiController]
    [Route("api/history")]
    public class StatisticsController : ControllerBase
    {

        private readonly IStatisticsService _statService;

        public StatisticsController(IStatisticsService statService)
        {
            _statService = statService;
        }

        /// <response code="200">Showing the history</response>
        /// <response code="401">Player was not authorized․ Missing access token.</response>

        [HttpGet]
        [ProducesResponseType(typeof(List<MatchHistoryResponse>), StatusCodes.Status200OK)]
        [ProducesResponseType(StatusCodes.Status401Unauthorized)]
        [ProducesResponseType(StatusCodes.Status500InternalServerError)]
        public IActionResult ShowHistory()
        {
            //throw new Exception("Test Exception");
            var history = _statService.ShowHistory();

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
            var leaderboard = _statService.ShowLeaderBoard();

            return Ok(leaderboard);
        }
    }
}
