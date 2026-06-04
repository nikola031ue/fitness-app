using fit.DTOs;

namespace fit.Services
{
    public interface IAuthService
    {
        /// <summary>Registers a new user. Returns null if email already exists.</summary>
        AuthResponse Register(RegisterRequest request);

        /// <summary>Authenticates a user. Returns null if credentials are invalid.</summary>
        AuthResponse Login(LoginRequest request);
    }
}
