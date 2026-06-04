using System;
using System.Collections.Generic;
using System.IdentityModel.Tokens.Jwt;
using System.Linq;
using System.Security.Claims;
using System.Text;
using Microsoft.Extensions.Options;
using Microsoft.IdentityModel.Tokens;
using MicroservicioAutosBusiness.Interfaces;
using MicroservicioAutosBusiness.Models.Settings;

namespace MicroservicioAutosBusiness.Services
{
    public class TokenService : ITokenService
    {
        private readonly JwtSettings _settings;

        public TokenService(IOptions<JwtSettings> options)
        {
            _settings = options.Value ?? new JwtSettings();
        }

        public (string token, DateTime expirationUtc) GenerateToken(int idUsuario, string username, string? correo, IEnumerable<string> roles)
        {
            if (string.IsNullOrWhiteSpace(_settings.SecretKey))
                throw new InvalidOperationException("JwtSettings:SecretKey no está configurado.");

            if (_settings.ExpirationMinutes <= 0)
                _settings.ExpirationMinutes = 60;

            var now = DateTime.UtcNow;
            var expiration = now.AddMinutes(_settings.ExpirationMinutes);

            var claims = new List<Claim>
            {
                new(JwtRegisteredClaimNames.Sub, idUsuario.ToString()),
                new(ClaimTypes.NameIdentifier, idUsuario.ToString()),
                new(JwtRegisteredClaimNames.UniqueName, username),
                new(ClaimTypes.Name, username),
                new(JwtRegisteredClaimNames.Jti, Guid.NewGuid().ToString("N")),
                new(JwtRegisteredClaimNames.Iat, new DateTimeOffset(now).ToUnixTimeSeconds().ToString(), ClaimValueTypes.Integer64),
            };

            if (!string.IsNullOrWhiteSpace(correo))
            {
                claims.Add(new Claim(JwtRegisteredClaimNames.Email, correo));
                claims.Add(new Claim(ClaimTypes.Email, correo));
            }

            foreach (var role in (roles ?? Enumerable.Empty<string>()).Where(r => !string.IsNullOrWhiteSpace(r)))
                claims.Add(new Claim(ClaimTypes.Role, role));

            var key = new SymmetricSecurityKey(Encoding.UTF8.GetBytes(_settings.SecretKey));
            var creds = new SigningCredentials(key, SecurityAlgorithms.HmacSha256);

            var jwt = new JwtSecurityToken(
                issuer: _settings.Issuer,
                audience: _settings.Audience,
                claims: claims,
                notBefore: now,
                expires: expiration,
                signingCredentials: creds);

            var token = new JwtSecurityTokenHandler().WriteToken(jwt);
            return (token, expiration);
        }
    }
}

