using Microsoft.AspNetCore.Mvc;
using ApiGateway.Models;
using ApiGateway.Services;

namespace ApiGateway.Controllers
{
    [ApiController]
    [Route("api/[controller]")]
    [Produces("application/json")]
    public class AuthController : ControllerBase
    {
        private readonly AuthService _authService;
        private readonly JwtService _jwtService;
        private readonly ILogger<AuthController> _logger;

        public AuthController(
            AuthService authService,
            JwtService jwtService,
            ILogger<AuthController> logger)
        {
            _authService = authService;
            _jwtService = jwtService;
            _logger = logger;
        }

        /// <summary>
        /// Авторизация пользователя
        /// </summary>
        /// <param name="request">Данные для входа</param>
        /// <returns>JWT токен и информация о пользователе</returns>
        [HttpPost("login")]
        [ProducesResponseType(typeof(LoginResponse), StatusCodes.Status200OK)]
        [ProducesResponseType(StatusCodes.Status401Unauthorized)]
        public async Task<ActionResult<LoginResponse>> Login([FromBody] LoginRequest request)
        {
            _logger.LogInformation("Попытка входа пользователя: {Username}", request.Username);

            var user = await _authService.AuthenticateAsync(request.Username, request.Password);

            if (user == null)
            {
                _logger.LogWarning("Неудачная попытка входа для пользователя: {Username}", request.Username);
                return Unauthorized(new LoginResponse
                {
                    Success = false,
                    Message = "Неверное имя пользователя или пароль"
                });
            }

            var token = _jwtService.GenerateToken(user);

            _logger.LogInformation("Пользователь {Username} успешно авторизован", request.Username);

            return Ok(new LoginResponse
            {
                Success = true,
                Token = token,
                User = user
            });
        }

        /// <summary>
        /// Проверка токена
        /// </summary>
        [HttpGet("validate")]
        [ProducesResponseType(typeof(bool), StatusCodes.Status200OK)]
        public IActionResult ValidateToken([FromHeader] string authorization)
        {
            if (string.IsNullOrEmpty(authorization) || !authorization.StartsWith("Bearer "))
            {
                return Ok(false);
            }

            var token = authorization.Substring("Bearer ".Length);
            var isValid = _jwtService.ValidateToken(token);
            return Ok(isValid);
        }
    }
}