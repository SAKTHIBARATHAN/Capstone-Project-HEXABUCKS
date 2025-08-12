using backend.Interface;
using backend.Models;
using Microsoft.EntityFrameworkCore;
using Microsoft.IdentityModel.Tokens;
using System.IdentityModel.Tokens.Jwt;
using System.Security.Claims;
using System.Text;

namespace backend.Repository
{
    public class TokenService : ITokenService
    {
        private readonly HexaBucksDbContext _context;
        private readonly IConfiguration _configuration;

        // Constructor that intializes the TokenService with an instance of the database context.
        public TokenService(HexaBucksDbContext context, IConfiguration configuration)
        {
            _context = context;
            _configuration = configuration;
        }

        public string GenerateJwtToken(string username, string role)
        {
            var claims = new[]
            {
            new Claim(ClaimTypes.Name, username),
            new Claim(ClaimTypes.Role, role)
        };

            var key = new SymmetricSecurityKey(Encoding.UTF8.GetBytes(_configuration["Jwt:Key"]));
            var creds = new SigningCredentials(key, SecurityAlgorithms.HmacSha256);

            var token = new JwtSecurityToken(
                issuer: _configuration["Jwt:Issuer"],
                audience: _configuration["Jwt:Audience"],
                claims: claims,
                expires: DateTime.Now.AddHours(1),
                signingCredentials: creds
            );

            return new JwtSecurityTokenHandler().WriteToken(token);
        }
        // Asynchronously saves a new refresh token to db
        public async Task SaveRefreshToken(string username, string token)
        {
            // Create a new refresh token object
            var refreshToken = new RefreshToken
            {
                Username = username, // set the username
                Token = token, // set the token value
                ExpiryDate = DateTime.UtcNow.AddDays(7) // set the expiry date 
            };

            // Add the new refresh token to the corresponding DbSet in the db
            _context.RefreshTokens.Add(refreshToken);
            // Save changes to Db Async
            await _context.SaveChangesAsync();
        }

        // Retrieve the username associated to specific refresh token
        public async Task<string> RetrieveUsernameByRefreshToken(string refreshToken)
        {
            // Find the refresh token and the exipry date
            var tokenRecord = await _context.RefreshTokens.FirstOrDefaultAsync(rt => rt.Token == refreshToken && rt.ExpiryDate > DateTime.UtcNow);
            // return the username if token found and valid, or else return null
            return tokenRecord?.Username;
        }

        // Delete a refresh token from Db
        public async Task<bool> RevokeRefreshToken(string refreshToken)
        {
            // Find the refresh token in the Db
            var tokenRecord = await _context.RefreshTokens.FirstOrDefaultAsync(rt => rt.Token == refreshToken);
            // if token exist, delete it
            if (tokenRecord != null)
            {
                _context.RefreshTokens.Remove(tokenRecord);
                // Save changes to the Db
                await _context.SaveChangesAsync();
                return true;
            }
            return false; // THe token not found
        }
    }
}
