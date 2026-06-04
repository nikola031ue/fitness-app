using System;
using fit.DTOs;
using fit.Infrastructure;
using fit.Models;
using fit.Repositories;

namespace fit.Services
{
    public class AuthService : IAuthService
    {
        private readonly IUserRepository _userRepository;

        public AuthService(IUserRepository userRepository)
        {
            _userRepository = userRepository;
        }

        public AuthResponse Register(RegisterRequest request)
        {
            if (_userRepository.EmailExists(request.Email))
                return null;

            var user = new User
            {
                FirstName = request.FirstName,
                LastName = request.LastName,
                Email = request.Email.ToLowerInvariant(),
                PasswordHash = BCrypt.Net.BCrypt.HashPassword(request.Password),
                Role = request.Role
            };

            var created = _userRepository.Create(user);
            return BuildAuthResponse(created);
        }

        public AuthResponse Login(LoginRequest request)
        {
            var user = _userRepository.GetByEmail(request.Email);

            if (user == null || !user.IsActive)
                return null;

            if (!BCrypt.Net.BCrypt.Verify(request.Password, user.PasswordHash))
                return null;

            user.LastLoginAt = DateTime.UtcNow;
            _userRepository.Update(user);

            return BuildAuthResponse(user);
        }

        private static AuthResponse BuildAuthResponse(User user)
        {
            var (token, expiresAt) = JwtHelper.GenerateToken(user);

            return new AuthResponse
            {
                Token = token,
                ExpiresAt = expiresAt,
                User = new UserDto
                {
                    Id = user.Id,
                    FirstName = user.FirstName,
                    LastName = user.LastName,
                    Email = user.Email,
                    Role = user.Role.ToString()
                }
            };
        }
    }
}
