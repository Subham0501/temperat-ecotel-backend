using System;
using System.Threading.Tasks;
using TemperatEcotel.Application.DTOs;
using TemperatEcotel.Application.Interfaces.Persistence;
using TemperatEcotel.Application.Interfaces.Services;
using TemperatEcotel.Domain.Entities;
using TemperatEcotel.Domain.Enums;

namespace TemperatEcotel.Application.Services
{
    public class AuthService : IAuthService
    {
        private readonly IUnitOfWork _unitOfWork;
        private readonly IPasswordHasher _passwordHasher;
        private readonly IJwtTokenGenerator _jwtTokenGenerator;

        public AuthService(IUnitOfWork unitOfWork, IPasswordHasher passwordHasher, IJwtTokenGenerator jwtTokenGenerator)
        {
            _unitOfWork = unitOfWork;
            _passwordHasher = passwordHasher;
            _jwtTokenGenerator = jwtTokenGenerator;
        }

        public async Task<AuthResponse> RegisterAsync(RegisterRequest request)
        {
            var existing = await _unitOfWork.Users.GetByEmailAsync(request.Email);
            if (existing != null)
            {
                return new AuthResponse { IsSuccess = false, Message = "Email already registered." };
            }

            var user = new User
            {
                FullName = request.FullName,
                Email = request.Email,
                PhoneNumber = request.PhoneNumber,
                PasswordHash = _passwordHasher.HashPassword(request.Password),
                Role = UserRole.Guest,
                IsActive = true
            };

            await _unitOfWork.Users.AddAsync(user);

            // Initialize Loyalty account for the Guest
            var loyalty = new LoyaltyAccount
            {
                UserId = user.Id,
                PointsBalance = 0,
                Tier = "Bronze"
            };
            await _unitOfWork.LoyaltyAccounts.AddAsync(loyalty);

            await _unitOfWork.CompleteAsync();

            return new AuthResponse
            {
                IsSuccess = true,
                Message = "Registration successful.",
                Role = user.Role.ToString(),
                FullName = user.FullName
            };
        }

        public async Task<AuthResponse> LoginAsync(LoginRequest request)
        {
            var user = await _unitOfWork.Users.GetByEmailAsync(request.Email);
            if (user == null || !_passwordHasher.VerifyPassword(request.Password, user.PasswordHash))
            {
                return new AuthResponse { IsSuccess = false, Message = "Invalid email or password." };
            }

            if (!user.IsActive)
            {
                return new AuthResponse { IsSuccess = false, Message = "Account is inactive." };
            }

            var token = _jwtTokenGenerator.GenerateToken(user);
            var refreshToken = _jwtTokenGenerator.GenerateRefreshToken("127.0.0.1"); // Simple IP mock

            user.RefreshTokens.Add(refreshToken);
            await _unitOfWork.CompleteAsync();

            return new AuthResponse
            {
                IsSuccess = true,
                Message = "Login successful.",
                Token = token,
                RefreshToken = refreshToken.Token,
                Role = user.Role.ToString(),
                FullName = user.FullName
            };
        }

        public async Task<AuthResponse> RefreshTokenAsync(TokenRequest request, string ipAddress)
        {
            var user = await _unitOfWork.Users.GetByRefreshTokenAsync(request.RefreshToken);
            if (user == null)
            {
                return new AuthResponse { IsSuccess = false, Message = "Invalid refresh token." };
            }

            // Find matching token
            RefreshToken? matchedToken = null;
            foreach (var rt in user.RefreshTokens)
            {
                if (rt.Token == request.RefreshToken)
                {
                    matchedToken = rt;
                    break;
                }
            }

            if (matchedToken == null || !matchedToken.IsActive)
            {
                return new AuthResponse { IsSuccess = false, Message = "Token is not active." };
            }

            // Rotate token
            var newRefreshToken = _jwtTokenGenerator.GenerateRefreshToken(ipAddress);
            matchedToken.RevokedAt = DateTime.UtcNow;
            matchedToken.RevokedByIp = ipAddress;
            matchedToken.ReplacedByToken = newRefreshToken.Token;

            user.RefreshTokens.Add(newRefreshToken);
            var jwtToken = _jwtTokenGenerator.GenerateToken(user);

            await _unitOfWork.CompleteAsync();

            return new AuthResponse
            {
                IsSuccess = true,
                Token = jwtToken,
                RefreshToken = newRefreshToken.Token,
                Role = user.Role.ToString(),
                FullName = user.FullName
            };
        }

        public async Task<bool> RevokeTokenAsync(string token, string ipAddress)
        {
            var user = await _unitOfWork.Users.GetByRefreshTokenAsync(token);
            if (user == null) return false;

            RefreshToken? matchedToken = null;
            foreach (var rt in user.RefreshTokens)
            {
                if (rt.Token == token)
                {
                    matchedToken = rt;
                    break;
                }
            }

            if (matchedToken == null || !matchedToken.IsActive) return false;

            matchedToken.RevokedAt = DateTime.UtcNow;
            matchedToken.RevokedByIp = ipAddress;

            await _unitOfWork.CompleteAsync();
            return true;
        }
    }
}
