using Microsoft.AspNetCore.Mvc;
using Chess.Application.Exceptions;
using Chess.Domain.Responses;
using Chess.Domain.Requests;
using Chess.Application.Interfaces;

namespace ChessAPI.Controllers
{
    [ApiController]
    [Route("api/account")]
    public class AccountController : ControllerBase
    {

        private readonly IAccountService _accountService;

        public AccountController(IAccountService accountService)
        {
            _accountService = accountService;
        }

        /// <response code="200">Register successful.</response>
        /// <response code="400">Invalid nickname or password</response>
        /// <response code="409">Not unique nickname. </response>
        [HttpPost("register")]
        [ProducesResponseType(typeof(string), StatusCodes.Status200OK)]
        [ProducesResponseType(typeof(ValidationProblemDetails), StatusCodes.Status400BadRequest)]
        [ProducesResponseType(typeof(string), StatusCodes.Status409Conflict)]
        [ProducesResponseType(StatusCodes.Status500InternalServerError)]
        public IActionResult RegisterPlayer([FromBody] RegisterRequest request)
        {
            try
            {
                _accountService.RegisterPlayer(request);

                return Ok("Account has been created");
            }
            //catch(InvalidNickOrPasException ex)
            //{
            //    return BadRequest(ex.Message);
            //}
            catch(NotUniqueNickException ex)
            {
                return Conflict(ex.Message);
            }
            //catch (LongNicknameException ex)
            //{
            //    return BadRequest(ex.Message);
            //}
            //catch (ShortPasswordException ex)
            //{
            //    return BadRequest(ex.Message);
            //}
        }


        /// <response code="200">Login successful. Access and Refresh tokens returned.</response>
        /// <response code="401">Incorrect password.</response>
        /// <response code="404">Incorrect login.</response>
        [HttpPost("login")]
        [ProducesResponseType(typeof(LoginResponse), StatusCodes.Status200OK)]
        [ProducesResponseType(typeof(ValidationProblemDetails), StatusCodes.Status400BadRequest)]
        [ProducesResponseType(typeof(string), StatusCodes.Status404NotFound)]
        [ProducesResponseType(typeof(string), StatusCodes.Status401Unauthorized)]
        [ProducesResponseType(StatusCodes.Status500InternalServerError)]
        public IActionResult Login([FromBody] LoginRequest request)
        {
            try
            {
                return Ok(_accountService.Login(request));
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
        /// <response code="401">Invalid Refresh Token.</response>
        [HttpPost("refresh")]
        [ProducesResponseType(typeof(LoginResponse), StatusCodes.Status200OK)]
        [ProducesResponseType(typeof(string), StatusCodes.Status401Unauthorized)]
        [ProducesResponseType(StatusCodes.Status500InternalServerError)]
        public IActionResult UpdateAccessToken([FromBody] string refreshToken)
        {
            try
            {
                return Ok(_accountService.GetToken(refreshToken));
            }
            catch(InValidRefreshTokenException ex)
            {
                return Unauthorized(ex.Message);
            }
        }
    }
}
