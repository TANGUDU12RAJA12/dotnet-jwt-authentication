using AuthenticationExample.Model;
using Microsoft.IdentityModel.Tokens;
using System.IdentityModel.Tokens.Jwt;
using System.Security.Claims;
using System.Text;

namespace AuthenticationExample.IServices.Services.AuthServices
{
    public class JwtServices  
    {
        private  readonly IConfiguration _configuration;

        public JwtServices(IConfiguration configuration)
        {
            _configuration = configuration;
        }

        public  string GenerateToken(User user)
        {
            var claims = new List<Claim>
        {
            new Claim(ClaimTypes.NameIdentifier,
                      user.Id.ToString()),

            new Claim(ClaimTypes.Name,
                      user.Name),

            new Claim(ClaimTypes.Email,
                      user.Email),

            new Claim(ClaimTypes.Role,
                      user.Role)
        };
            

            var key =
                new SymmetricSecurityKey(
                    Encoding.UTF8.GetBytes(_configuration["Jwt:Key"]!));

            var credentials =
                new SigningCredentials(
                    key,
                    SecurityAlgorithms.HmacSha256);

            var token =
                new JwtSecurityToken(
                    issuer: _configuration["Jwt:Issuer"],

                    audience: _configuration["Jwt:Audience"],

                    claims: claims,

                    expires: DateTime.UtcNow.AddMinutes(1),

                    signingCredentials: credentials);

            return new JwtSecurityTokenHandler().WriteToken(token);
        }

        public RefreshToken GenerateRefreshToken()
        {
            return new RefreshToken
            {
                Token = Guid.NewGuid().ToString(),

                Created = DateTime.UtcNow,

                Expires = DateTime.UtcNow.AddMinutes(2),

                IsRevoked = false
            };
        }
    }
}
