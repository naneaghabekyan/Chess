using Microsoft.AspNetCore.Mvc;
using Models;
using Chess.Application.Services.UserService;
using Chess.Application.Exceptions;
using Chess.Domain.Responses;

namespace ChessAPI.Controllers
{
    [ApiController]
    [Route("api/[controller]")]
    public class accountController : ControllerBase
    {

        private AccountService account = new AccountService();

        /// <response code="200">Register successful.</response>
        /// <response code="400">Invalid nickname or password</response>
        /// <response code="409">Not unique nickname. </response>
        [HttpPost("register")]
        [ProducesResponseType(typeof(string), StatusCodes.Status200OK)]
        [ProducesResponseType(typeof(string), StatusCodes.Status400BadRequest)]
        [ProducesResponseType(typeof(string), StatusCodes.Status409Conflict)]
        [ProducesResponseType(StatusCodes.Status500InternalServerError)]
        public IActionResult RegisterPlayer([FromBody] RegisterRequest request)
        {
            try
            {
                account.RegisterPlayer(request.Nickname, request.Password);

                return Ok("Account has been created");
            }
            catch(InvalidNickOrPasException ex)
            {
                return BadRequest(ex.Message);
            }
            catch(NotUniqueNickException ex)
            {
                return Conflict(ex.Message);
            }
            catch (LongNicknameException ex)
            {
                return BadRequest(ex.Message);
            }
            catch (ShortPasswordException ex)
            {
                return BadRequest(ex.Message);
            }
        }

       
        /// <response code="200">Login successful. Access and Refresh tokens returned.</response>
        /// <response code="401">Incorrect password.</response>
        /// <response code="404">Incorrect login.</response>
        [HttpPost("login")]
        [ProducesResponseType(typeof(LoginResponse),StatusCodes.Status200OK)]
        [ProducesResponseType(typeof(string), StatusCodes.Status404NotFound)]
        [ProducesResponseType(typeof(string), StatusCodes.Status401Unauthorized)]
        [ProducesResponseType(StatusCodes.Status500InternalServerError)]
        public IActionResult Login([FromBody] RegisterRequest request)
        {
            try
            {
                var token = account.Login(request.Nickname, request.Password);
                return Ok(token);
            }
            catch (PlayerNotFoundException ex)
            {
                return NotFound(ex.Message);
            }
            catch (IncorrectPasswordException ex)
            {
                return Unauthorized(ex.Message);
            }
        }


        /// <response code="200">Access and Refresh tokens returned.</response>
        /// <response code="404">Invalid Refresh Token.</response>
        [HttpPost("refresh")]
        [ProducesResponseType(typeof(LoginResponse), StatusCodes.Status200OK)]
        [ProducesResponseType(typeof(string), StatusCodes.Status404NotFound)]
        [ProducesResponseType(typeof(string), StatusCodes.Status401Unauthorized)]
        [ProducesResponseType(StatusCodes.Status500InternalServerError)]
        public IActionResult UpdateAccessToken([FromBody] string refreshToken)
        {
            try
            {
                return Ok(account.GetToken(refreshToken));
            }
            catch(InValidRefreshTokenException ex)
            {
                return Unauthorized(ex.Message);
            }
        }
    }
}
