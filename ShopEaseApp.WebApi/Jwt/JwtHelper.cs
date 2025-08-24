using Microsoft.IdentityModel.Tokens;
using System.IdentityModel.Tokens.Jwt;
using System.Security.Claims;
using System.Security.Cryptography;
using System.Text;

namespace ShopEaseApp.WebApi.Jwt
{
    public static class JwtHelper
    {
        public static string GenerateToken(JwtTokenDto jwtTokenDto)
        {
            var secretKey = new SymmetricSecurityKey(Encoding.UTF8.GetBytes(jwtTokenDto.SecretKey));

            var credentials= new SigningCredentials(secretKey,SecurityAlgorithms.HmacSha256);

            var claims = new List<Claim>
            {
                new Claim(JwtClaimNames.Id,jwtTokenDto.Id.ToString()),
                new Claim(JwtClaimNames.Email,jwtTokenDto.Email),
                new Claim(JwtClaimNames.FirstName,jwtTokenDto.FirstName),
                new Claim(JwtClaimNames.LastName,jwtTokenDto.LastName),
                new Claim(JwtClaimNames.UserType,jwtTokenDto.UserType.ToString()),


                new Claim(ClaimTypes.Role,jwtTokenDto.UserType.ToString())
            };

            var expireMinute = DateTime.Now.AddMinutes(jwtTokenDto.ExpireMunites);

            var tokenDescriptor = new JwtSecurityToken(jwtTokenDto.Issuer,jwtTokenDto.Audience,claims,null,expireMinute,credentials);

            var token=new JwtSecurityTokenHandler().WriteToken(tokenDescriptor);

            return token;

        }
    }
}
