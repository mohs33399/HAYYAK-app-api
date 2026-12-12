using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using API.Data;
using System.Security.Cryptography;
using API.Entities;
using API.DTOs;
using API.Interfaces;
using API.Services;
using API.Extensions;




namespace API.Controllers
{
    [ApiController]
    [Route("api/[controller]")]
    public class AccountController(AppDbContext context, ITokenService tokenService) : BaseApiController
    {
        [HttpPost("register")]
        public async Task<ActionResult<UserDto>> Register(RegisterDto dto)
        {
        if (await EmailExists(dto.Email)) return BadRequest("Email is already taken");
           using  var hmac =new HMACSHA512();
           
          var user = new AppUser
          {
              DisplayName = dto.DisplayName,
              Email = dto.Email,
              PasswordHash = hmac.ComputeHash(System.Text.Encoding.UTF8.GetBytes(dto.Password)),
              PasswordSalt = hmac.Key
                
          };
          
                context.Users.Add(user);
                await context.SaveChangesAsync();
                
                return new UserDto
                {
                    Id = user.Id,
                    DisplayName = user.DisplayName,
                    Email = user.Email,
                    Token = tokenService.CreateToken(user)
                };
        }

      [HttpPost("login")]
      public async Task<ActionResult<UserDto>> Login(LoginDto loginDto)
        {
            var user = await context.Users.FirstOrDefaultAsync(x=> x.Email == loginDto.Email);
            if (user == null) return Unauthorized("Invalid Email");

            var hmac = new HMACSHA512(user.PasswordSalt);
            var computedHash = hmac.ComputeHash(System.Text.Encoding.UTF8.GetBytes(loginDto.Password));
            for (int i = 0; i < computedHash.Length; i++)
            {
                if (computedHash[i] != user.PasswordHash[i]) return Unauthorized("Invalid Password");
            }
            
            return user.ToDto(tokenService);
        }
            

    public async Task<bool> EmailExists(string email)
      {
          return await context.Users.AnyAsync(x => x.Email.ToLower() == email.ToLower());
      }
    }
}