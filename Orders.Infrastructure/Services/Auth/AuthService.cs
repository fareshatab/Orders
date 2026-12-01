using AutoMapper;
using Microsoft.AspNetCore.Identity;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Options;
using Microsoft.IdentityModel.Tokens;
using Orders.API.Data;
using Orders.Core.Constants;
using Orders.Core.Dtos;
using Orders.Core.Exceptions;
using Orders.Core.Options;
using Orders.Core.ViewModels;
using Orders.Data.Models;
using System;
using System.Collections.Generic;
using System.IdentityModel.Tokens.Jwt;
using System.Security.Claims;
using System.Text;
using System.Threading.Tasks;

namespace Orders.Infrastructure.Services.Auth
{
    public class AuthService : IAuthService
    {
        private readonly OrdersDbContext _db;
        private readonly UserManager<User> _userManager;
        private readonly IMapper _mapper;
        private readonly JwtOptions _Options;
        public AuthService(OrdersDbContext db, UserManager<User> userManager , IMapper mapper, IOptions<JwtOptions> jwtOptions)
        {
            _db = db;
            _userManager = userManager;
            _mapper = mapper;
            _Options = jwtOptions.Value;
        }
      

        public async Task<LoginResponseViewModel> Login(LoginDto dto)
        {
            var user = await _db.Users.SingleOrDefaultAsync(x => x.UserName == dto.UserName);
            if (user == null)
            {
                throw new InvalidUsernameOrPassword();
            }
            var result = await _userManager.CheckPasswordAsync(user, dto.Password);
            if (!result)
            {
                throw new InvalidUsernameOrPassword();
            }
            var accessToken = await GenerateAccessToken(user);

            var userVm = _mapper.Map<UserViewModel>(user);
            var loginResponse = new LoginResponseViewModel
            {
                AccessToken = accessToken,
                User = userVm
            };

            return loginResponse;
        }
        private async Task<AccessTokenViewModel> GenerateAccessToken(User user)
        {
            var roles = await _userManager.GetRolesAsync(user);

            var claims = new List<Claim>()
            {
            new Claim(JwtRegisteredClaimNames.Sub, user.UserName),
            new Claim(Claims.Phone, user.PhoneNumber),
            new Claim(Claims.UserId,user.Id),
            new Claim(JwtRegisteredClaimNames.Jti, Guid.NewGuid().ToString())
            };

            if (roles.Any())
            {
                claims.Add(new Claim(ClaimTypes.Role, string.Join(",", roles)));
            }

            var key = new SymmetricSecurityKey(Encoding.UTF8.GetBytes(_Options.SigningKey));
            var credentials = new SigningCredentials(key, SecurityAlgorithms.HmacSha256);

            var expires = DateTime.Now.AddMonths(7);

            var accessToken = new JwtSecurityToken(_Options.Issuer,
                _Options.Issuer,
                claims,
                expires: expires,
                signingCredentials: credentials
            );

            var result = new AccessTokenViewModel
            {
                AccessToken = new JwtSecurityTokenHandler().WriteToken(accessToken),
                ExpireAt = expires
            };

           
            return result;
        }


    }
}
