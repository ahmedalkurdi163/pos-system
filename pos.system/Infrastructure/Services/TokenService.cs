using Domain.Constract;
using Domain.Entities;
using Microsoft.AspNetCore.Identity;
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.Logging;
using Microsoft.IdentityModel.Tokens;
using System;
using System.Collections.Generic;
using System.IdentityModel.Tokens.Jwt;
using System.Linq;
using System.Security.Claims;
using System.Security.Cryptography;
using System.Text;
using System.Threading.Tasks;

namespace Infrastructure.Services
{
    public class TokenService : ITokenService
    {
        private readonly SymmetricSecurityKey securityKey;
        private readonly string validIssuer;
        private readonly string validAudience;
        private readonly double expires;
        private readonly UserManager<ApplicationUser> userManager;
        private readonly ILogger<TokenService> logger;

        public TokenService(IConfiguration configuration, UserManager<ApplicationUser> userManager, ILogger<TokenService> logger)
        {
            this.userManager = userManager;
            this.logger = logger;

            var JwtSetting = configuration.GetSection("JwtSetting").Get<JwtSettings>();
            if (JwtSetting is null || string.IsNullOrEmpty(JwtSetting.Key))
            {
                throw new InvalidOperationException("JWT secret Key is not configured");
            }

            securityKey = new SymmetricSecurityKey(Encoding.UTF8.GetBytes(JwtSetting.Key));
            validIssuer = JwtSetting.ValidIssuer;
            validAudience = JwtSetting.ValidAudience;
            expires = JwtSetting.Expires;
        }
        public async Task<string> GenerateTokenAsync(ApplicationUser user)
        {
            var signingCredentials = new SigningCredentials(securityKey, SecurityAlgorithms.HmacSha256);
            var claims = await GetClaimes(user);
            var tokenOptions = GenerateTokenOptions(signingCredentials, claims);
            return new JwtSecurityTokenHandler().WriteToken(tokenOptions);
        }
        private async Task<List<Claim>> GetClaimes(ApplicationUser user)
        {
            var claims = new List<Claim>()
            {
                new Claim(ClaimTypes.Name, user?.UserName ?? string.Empty),
                new Claim(ClaimTypes.NameIdentifier, user.Id),
                new Claim(ClaimTypes.Email, user.Email),
                new Claim("FirstName", user.FirstName),
                new Claim("LastName", user.LastName),
                //new Claim("Gender", user.Gender),
            };
            var roles = await userManager.GetRolesAsync(user);
            claims.AddRange(roles.Select(role => new Claim(ClaimTypes.Role, role)));

            return claims;
        }


        private JwtSecurityToken GenerateTokenOptions(SigningCredentials signingCredentials, List<Claim> claims)
        {
            return new JwtSecurityToken(
                issuer: this.validIssuer,
                audience: this.validAudience,
                claims: claims,
                expires: DateTime.Now.AddMinutes(this.expires),
                signingCredentials: signingCredentials
            );
        }

        // Generate a refresh token as a random base64 string
        public string GenerateRefreshToken()
        {
            var randomNumber = new byte[64];
            using var rng = RandomNumberGenerator.Create();
            rng.GetBytes(randomNumber);
            var refreshToken = Convert.ToBase64String(randomNumber);
            return refreshToken;
        }
    }

}