using System;
using System.Security.Claims;
using TemperatEcotel.Domain.Entities;

namespace TemperatEcotel.Application.Interfaces.Services
{
    public interface IPasswordHasher
    {
        string HashPassword(string password);
        bool VerifyPassword(string password, string hashedPassword);
    }

    public interface IJwtTokenGenerator
    {
        string GenerateToken(User user);
        RefreshToken GenerateRefreshToken(string ipAddress);
    }
}
