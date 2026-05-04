using AutoMapper;
using DocumentFormat.OpenXml.Office2010.CustomUI;
using Microsoft.AspNetCore.Http.HttpResults;
using Microsoft.AspNetCore.Mvc;
using Microsoft.CodeAnalysis.CSharp.Syntax;
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.Logging;
using Microsoft.IdentityModel.Tokens;
using Microsoft.SqlServer.Server;
using SMS.EF;
using SMS.Models.Database.Users;
using SMS.Models.ViewModels.Users;
using System;
using System.IdentityModel.Tokens.Jwt;
using System.Linq;
using System.Security.Claims;
using System.Security.Cryptography;
using System.Text;
using System.Text.RegularExpressions;
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.Logging;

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

            var key = new SymmetricSecurityKey(Encoding.UTF8.GetBytes(_configuration["JWT:Key"] ?? ""));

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

        public string GenerateAccessRefreshToken(string username, string Role)
        {
            var claims = new[]
            {
                new Claim (ClaimTypes. Name, username),
                new Claim (ClaimTypes. Role, Role)
            };

            var key = new SymmetricSecurityKey(Encoding.UTF8.GetBytes(_configuration["JWT:Key"]??""));

            var creds = new SigningCredentials(key, SecurityAlgorithms.HmacSha256);

            var expires = DateTime.UtcNow.AddMinutes(Convert.ToDouble(_configuration["JWT:RefreshTokenExpiryDays"]));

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


        public string GetRefreshToken(APIRefreshToken refere)
        {
          
            if (string.IsNullOrWhiteSpace(refere.oldtoken) || string.IsNullOrWhiteSpace(refere.oldrefreshtoken))
            {
                return "401 Unauthorized - Missing token or refresh token";
            }

            if (refere.oldtoken.Length < 32 || refere.oldrefreshtoken.Length > 256)
            {
                return "400 Bad Request - Invalid refresh token length";
            }

            // Optional: Regex check (only alphanumeric)
            if (!Regex.IsMatch(refere.oldrefreshtoken, "^[a-zA-Z0-9]+$"))
            {
                return "400 Bad Request - Invalid refresh token format";
            }

            // Token logic goes here
            var query = _context.RefreshToken.Where(x => x.TokenId ==refere.oldtoken && x.RefreshUserToken == refere.oldrefreshtoken).Select(x => new
            {
                UserId = x.UserId,
            }).FirstOrDefault();

            if (query!=null)
            {
                // Get the user by usercode
                var userdetail = _context.Users.FirstOrDefault(x => x.Id == query.UserId);


                if (userdetail == null)
                {
                    // Handle not found user
                    return "401 Unauthorized";
                }
                if (userdetail.isactive == false)
                {
                    // Handle not found user
                    return "401 Unauthorized";
                }
                // Get the role using user's RoleId
                var userRole = _context.Roles.FirstOrDefault(role => role.id == userdetail.RoleId);

                if (userRole?.isactive == false)
                {
                    // Handle missing role
                    return "401 Unauthorized";
                }
                if (userRole == null)
                {
                    // Handle missing role
                    return "401 Unauthorized";
                }

                // Generate tokens
                refere.newtoken = GenerateAccessRefreshToken(userdetail.UserId,userRole.role??"");
                refere.newrefreshtoken = GenerateRefreshToken(userdetail.Id);
                
                
            }
            return "";
        }


    }
}
