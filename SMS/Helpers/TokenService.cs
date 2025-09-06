using AutoMapper;
using DocumentFormat.OpenXml.Office2010.CustomUI;
using Microsoft.AspNetCore.Http.HttpResults;
using Microsoft.AspNetCore.Mvc;
using Microsoft.CodeAnalysis.CSharp.Syntax;
using Microsoft.IdentityModel.Tokens;
using Microsoft.SqlServer.Server;
using SMS.EF;
using SMS.Models.Database.Users;
using System.IdentityModel.Tokens.Jwt;
using System.Security.Claims;
using System.Security.Cryptography;
using System.Text;
using System.Text.RegularExpressions;

namespace SMS.Helpers
{
    public class TokenService
    {
        private readonly ILogger _logger;
        private readonly IConfiguration _configuration;
        private readonly SMSAppDBContext _context;
        private readonly IMapper _mapper;

        public TokenService(IConfiguration configuration, IMapper mapper,ILogger logger,SMSAppDBContext context)
        {
            _logger= logger;
            _configuration= configuration;
            _context= context;
            _mapper= mapper;
        }

        public string GenerateAccessToken(string username, string Role)
        {
            var claims = new[]
            {
                new Claim (ClaimTypes. Name, username),
                new Claim (ClaimTypes. Role, Role)
            };

            var key = new SymmetricSecurityKey(Encoding.UTF8.GetBytes(_configuration["JWT:Key"]));

            var creds = new SigningCredentials(key, SecurityAlgorithms.HmacSha256);

            var expires = DateTime.UtcNow.AddMinutes(Convert.ToDouble(_configuration["JWT:AccessTokenExpiryMinutes"]));

            var token = new JwtSecurityToken(
                issuer: _configuration["JWT: Issuer"],
                audience: _configuration["JWT: Audience"],
                claims: claims,
                expires: expires,
                signingCredentials: creds);

            return new JwtSecurityTokenHandler().WriteToken(token);

        }

        public string GenerateRefreshToken(int userId)
        {
            var tokenId = Guid.NewGuid().ToString();

            var refreshToken = Convert.ToBase64String(RandomNumberGenerator.GetBytes(64));

            // Set the expiry for the refresh token

            var expiryDays = Convert.ToInt32(5);

            var expiryDate = DateTime.UtcNow.AddDays(expiryDays);

            var token = new RefreshToken
            {
                UserId = userId,
                TokenId = tokenId,
                RefreshUserToken = refreshToken,
                Createon = DateTime.Now
            };

            _context.RefreshToken.Add(token);
            _context.SaveChanges();
            return refreshToken;

        }


        public string GetRefreshToken(string token, string refreshToken)
        {
            if (string.IsNullOrWhiteSpace(token) || string.IsNullOrWhiteSpace(refreshToken))
            {
                return "401 Unauthorized - Missing token or refresh token";
            }

            if (refreshToken.Length < 32 || refreshToken.Length > 256)
            {
                return "400 Bad Request - Invalid refresh token length";
            }

            // Optional: Regex check (only alphanumeric)
            if (!Regex.IsMatch(refreshToken, "^[a-zA-Z0-9]+$"))
            {
                return "400 Bad Request - Invalid refresh token format";
            }

            // Token logic goes here
            var query = _context.RefreshToken.Where(x => x.TokenId == token && x.RefreshUserToken == refreshToken).Select(x => new
            {
                UserId = x.UserId,
            }).FirstOrDefault();

            if (query!=null)
            {
                // Get the user by usercode
                var userdetail = _context.Users
                    .FirstOrDefault(x => x.usercode == query.UserId);

                if (userdetail == null)
                {
                    // Handle not found user
                    return "401 Unauthorized";
                }

                // Get the role using user's RoleId
                var userRole = _context.Roles
                    .FirstOrDefault(role => role.id == userdetail.RoleId);

                if (userRole == null)
                {
                    // Handle missing role
                    return "401 Unauthorized";
                }

                // Generate tokens
                var tokens = GenerateAccessToken(userdetail.username, userRole.role);
                var refreshtokens = GenerateRefreshToken(userdetail.usercode);
                

            }
            return "new_refresh_token"; // Replace with actual logic
        }


    }
}
