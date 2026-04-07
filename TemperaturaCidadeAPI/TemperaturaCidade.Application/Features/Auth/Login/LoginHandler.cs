using TemperaturaCidade.Application.DTOs;
using TemperaturaCidade.Application.Interfaces;

namespace TemperaturaCidade.Application.Features.Auth.Login
{
    public class LoginHandler
    {
        private readonly IUserRepository _userRepository;
        private readonly IJwtService _jwtService;
        private readonly IPasswordHasher _passwordHasher;

        public LoginHandler(IUserRepository userRepository, IJwtService jwtService, IPasswordHasher passwordHasher)
        {
            _userRepository = userRepository;
            _jwtService = jwtService;
            _passwordHasher = passwordHasher;
        }

        public async Task<AuthResponse> ExecuteAsync(LoginCommand command, CancellationToken ct = default)
        {
            var user = await _userRepository.GetByEmailAsync(command.Email, ct);

            if (user is null || !_passwordHasher.Verify(command.Password, user.PasswordHash))
                throw new UnauthorizedAccessException("E-mail ou senha inválidos.");

            var token = _jwtService.GenerateToken(user);
            return new AuthResponse(token, user.Email);
        }
    }
}
