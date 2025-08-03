using System;
using System.IdentityModel.Tokens.Jwt;
using System.Security.Claims;
using System.Text;
using System.Threading.Tasks;
using Microsoft.Extensions.Configuration;
using Microsoft.IdentityModel.Tokens;
using MiniSurveyApp.Data.Interfaces;
using MiniSurveyApp.Data.Models.Entities;
using MiniSurveyApp.Service.Interfaces;

namespace MiniSurveyApp.Service.Services
{
    public class AuthService : IAuthService
    {
        private readonly IUserRepository _userRepo;
        private readonly IConfiguration _config;

        public AuthService(IUserRepository userRepo, IConfiguration config)
        {
            _userRepo = userRepo;
            _config = config;
        }

        public async Task<string> LoginAsync(string username, string password)
        { 
            var user = await _userRepo.GetByCredentialsAsync(username, password);
            if (user == null)
            {
                return null;  
            } 
            return GenerateJwtToken(user);
        }

        public async Task<string> RegisterAsync(string username, string password)
        {
             
            var newUser = new User { Username = username, PasswordHash = password };
            await _userRepo.CreateUserAsync(newUser); 
            return GenerateJwtToken(newUser);
        }

        private string GenerateJwtToken(User user)
        { 
            string key = _config["Jwt:Key"];
            string issuer = _config["Jwt:Issuer"];
            string audience = _config["Jwt:Audience"];
           
            var claims = new[]
            {
                new Claim(JwtRegisteredClaimNames.Sub, _config["Jwt:Subject"] ?? "MiniSurveyAccessToken"),
                new Claim("UserId", user.UserId.ToString()),
                new Claim("Username", user.Username)
            };

            var keyBytes = Encoding.UTF8.GetBytes(key);
            var securityKey = new SymmetricSecurityKey(keyBytes);
            var credentials = new SigningCredentials(securityKey, SecurityAlgorithms.HmacSha256);
           
            var tokenDescriptor = new JwtSecurityToken(issuer, audience, claims,
                                expires: DateTime.UtcNow.AddHours(1), signingCredentials: credentials);
            string token = new JwtSecurityTokenHandler().WriteToken(tokenDescriptor);
            return token;
        }
    }
}
