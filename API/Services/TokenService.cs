using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.Linq;
using System.Security.Claims;
using System.Threading.Tasks;
using API.Entities;
using API.Interfaces;
using Microsoft.Extensions.Configuration;
using Microsoft.IdentityModel.Tokens;
using System.IdentityModel.Tokens.Jwt;
namespace API.Services
{
    public class TokenService(IConfiguration config) : ITokenService
    {
        public string CreateToken(AppUser user)
        {

             var tokenKey = config["tokenKey"] ?? throw new Exception("Token key not found in configuration.");
             if(tokenKey.Length <64)
             {
                throw new Exception("Token key must be at least 64 characters long.");
             }
             var key = new SymmetricSecurityKey(System.Text.Encoding.UTF8.GetBytes(tokenKey));

             var creds = new SigningCredentials(key, SecurityAlgorithms.HmacSha512Signature);

             var claims = new List<Claim>
             {
                new(ClaimTypes.Email, user.Email),
                new(ClaimTypes.NameIdentifier, user.Id.ToString())
             };

                var tokenDescriptor = new SecurityTokenDescriptor
                {
                    Subject = new ClaimsIdentity(claims),
                    Expires = DateTime.Now.AddDays(7),
                    SigningCredentials = creds
                };

                var tokenHandler = new JwtSecurityTokenHandler();
                var token = tokenHandler.CreateToken(tokenDescriptor);




            return tokenHandler.WriteToken(token);
        }
    }
}