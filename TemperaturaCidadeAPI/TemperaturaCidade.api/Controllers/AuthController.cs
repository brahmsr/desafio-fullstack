using Microsoft.AspNetCore.Mvc;
using TemperaturaCidade.Application.DTOs;
using TemperaturaCidade.Application.Features.Auth.Login;
using TemperaturaCidade.Application.Features.Auth.Register;

namespace TemperaturaCidade.api.Controllers
{
    [ApiController]
    [Route("api/auth")]
    [Produces("application/json")]
    public class AuthController : ControllerBase
    {
        private readonly RegisterUserHandler _registerHandler;
        private readonly LoginHandler _loginHandler;

        public AuthController(RegisterUserHandler registerHandler, LoginHandler loginHandler)
        {
            _registerHandler = registerHandler;
            _loginHandler = loginHandler;
        }

        /// <summary>Cria uma nova conta com e-mail e senha.</summary>
        [HttpPost("register")]
        [ProducesResponseType(typeof(AuthResponse), StatusCodes.Status201Created)]
        [ProducesResponseType(StatusCodes.Status400BadRequest)]
        [ProducesResponseType(StatusCodes.Status409Conflict)]
        public async Task<ActionResult<AuthResponse>> Register([FromBody] RegisterRequest request, CancellationToken ct)
        {
            if (string.IsNullOrWhiteSpace(request.Email) || string.IsNullOrWhiteSpace(request.Password))
                return BadRequest("E-mail e senha são obrigatórios.");

            try
            {
                var result = await _registerHandler.ExecuteAsync(new RegisterUserCommand(request.Email, request.Password), ct);
                return StatusCode(StatusCodes.Status201Created, result);
            }
            catch (InvalidOperationException ex)
            {
                return Conflict(ex.Message);
            }
        }

        /// <summary>Autentica com e-mail e senha e retorna um token JWT.</summary>
        [HttpPost("login")]
        [ProducesResponseType(typeof(AuthResponse), StatusCodes.Status200OK)]
        [ProducesResponseType(StatusCodes.Status401Unauthorized)]
        public async Task<ActionResult<AuthResponse>> Login([FromBody] LoginRequest request, CancellationToken ct)
        {
            try
            {
                var result = await _loginHandler.ExecuteAsync(new LoginCommand(request.Email, request.Password), ct);
                return Ok(result);
            }
            catch (UnauthorizedAccessException)
            {
                return Unauthorized("E-mail ou senha inválidos.");
            }
        }
    }
}
