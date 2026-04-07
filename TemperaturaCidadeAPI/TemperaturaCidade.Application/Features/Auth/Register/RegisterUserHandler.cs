using TemperaturaCidade.Application.DTOs;
using TemperaturaCidade.Application.Interfaces;
using TemperaturaCidade.Domain.Entities;

namespace TemperaturaCidade.Application.Features.Auth.Register
{
    public class RegisterUserHandler
    {
        private readonly IUserRepository _userRepository;
        private readonly IJwtService _jwtService;
        private readonly IPasswordHasher _passwordHasher;

        public RegisterUserHandler(IUserRepository userRepository, IJwtService jwtService, IPasswordHasher passwordHasher)
        {
            _userRepository = userRepository;
            _jwtService = jwtService;
            _passwordHasher = passwordHasher;
        }

        public async Task<AuthResponse> ExecuteAsync(RegisterUserCommand command, CancellationToken ct = default)
        {
            var existing = await _userRepository.GetByEmailAsync(command.Email, ct);
            if (existing is not null)
                throw new InvalidOperationException("E-mail já cadastrado.");

            var hash = _passwordHasher.Hash(command.Password);
            var user = User.Create(command.Email, hash);

            await _userRepository.AddAsync(user, ct);

            var token = _jwtService.GenerateToken(user);
            return new AuthResponse(token, user.Email);
        }
    }
}
