using ECommerce.Application.Contracts;
using Microsoft.Extensions.Options;
using Microsoft.IdentityModel.Tokens;
using System;
using System.Collections.Generic;
using System.IdentityModel.Tokens.Jwt;
using System.Linq;
using System.Security.Claims;
using System.Text;
using System.Threading.Tasks;

namespace ECommerce.Infrastructure.Services
{
    public class TokenService : ITokenService
    {
        private readonly JWTSett _jWTSett;
        public TokenService(IOptions<JWTSett> jwtoptions)
        {
            _jWTSett = jwtoptions.Value;
        }

        public string CreateToken(string userId, string email, string userName, IReadOnlyList<string> roles)
        {
            // Claims [Payload]

            var claims = new List<Claim>()
            {
                new Claim(ClaimTypes.NameIdentifier , userId),
                new Claim(ClaimTypes.Email , email),
                new Claim(ClaimTypes.Name , userName)
            };

            claims.AddRange(roles.Select(roles => new Claim(ClaimTypes.Role, roles)));

            // Type , Security Algo
            var secKey = _jWTSett.SecurityKey;

            if (string.IsNullOrEmpty(secKey))

                throw new InvalidOperationException("SecurityKey is Empty !");

            if (secKey.Length < 20)

                throw new InvalidOperationException("SecurityKey Too Short ");

            var key = new SymmetricSecurityKey(Encoding.UTF8.GetBytes(secKey));

            var credentials = new SigningCredentials(key , SecurityAlgorithms.HmacSha256);


            var token = new JwtSecurityToken
                (
                   issuer : _jWTSett.Issuer,
                   audience: _jWTSett.Audience,
                   claims : claims,
                   expires: DateTime.UtcNow.AddMinutes(_jWTSett.ExpirationMinutes),
                   signingCredentials : credentials


                );
            return new JwtSecurityTokenHandler().WriteToken(token);

        }

    }

    public class JWTSett
    {
        public string SecurityKey { get; set; } = default!;
        public string Issuer { get; set; } = default!;
        public string Audience { get; set; } = default!;
        public int ExpirationMinutes { get; set; } = default!; 
    }
}
