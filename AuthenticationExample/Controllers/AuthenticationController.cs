using AuthenticationExample.Dtos.UserDtos;
using AuthenticationExample.IServices;
using AuthenticationExample.IServices.Services.AuthServices;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Internal;

namespace AuthenticationExample.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class AuthenticationController : ControllerBase
    {
        private readonly IRegisterServices _registerServices;
        private readonly ILoginServices _loginServices;
        private readonly ApplicationDbContext _context;
        private readonly JwtServices _jwtServices;
        public AuthenticationController(IRegisterServices registerServices , ILoginServices loginServices , JwtServices jwtServices , ApplicationDbContext applicationDb)
        {
            _registerServices = registerServices;
            _loginServices = loginServices;
            _jwtServices = jwtServices;
            _context = applicationDb;
        }
        [AllowAnonymous]

        [HttpPost("register")]
        public async Task<IActionResult> Register(RegisterRequest request)
        {
            var response = await _registerServices.RegisterUser(request);
            return Ok(response);
        }
        
        [HttpPost("login")]
        [AllowAnonymous]
        public async Task<IActionResult> Login(LoginRequest? loginRequest)
        {
            var user = await _loginServices.ValidateUser(loginRequest);
            if (user == null)
            {
               return Unauthorized();
            }
            var accesstoken = _jwtServices.GenerateToken(user);
            var refreshToken = _jwtServices.GenerateRefreshToken();

            refreshToken.UserId = user.Id;
            
            _context.RefreshTokens.Add(refreshToken);

            _context.SaveChanges();
            // Combine response and message into a single object for Ok(...)
            return Ok(new { AccessToken = accesstoken,
                RefreshToken = refreshToken.Token,
                Expiration = DateTime.UtcNow.AddMinutes(1)  });        }


        [HttpPost("refresh")]
        [AllowAnonymous]
        public async Task<IActionResult> RefreshToken(RefreshTokenRequest request)
        {
            // Find the refresh token
            var oldRefreshToken = await _context.RefreshTokens
         .Include(x => x.User)
         .FirstOrDefaultAsync(x => x.Token == request.RefreshToken);

            // Check if token exists
            if (oldRefreshToken == null)
                return Unauthorized("Invalid Refresh Token.");

            // Check if token is expired
            if (oldRefreshToken.IsRevoked)
                return Unauthorized("Refresh Token already revoked.");


            // Check if token has been revoked
            if (oldRefreshToken.Expires <= DateTime.UtcNow)
                return Unauthorized("Refresh Token expired.");


            // Generate a new Access Token
            var newAccessToken =
                _jwtServices.GenerateToken(oldRefreshToken.User);

            var newRefreshToken =
                _jwtServices.GenerateRefreshToken();

            newRefreshToken.UserId = oldRefreshToken.UserId;

            // Rotate Token
            oldRefreshToken.IsRevoked = true;

            oldRefreshToken.RevokedAt = DateTime.UtcNow;

            oldRefreshToken.ReplacedByToken = newRefreshToken.Token;

            // Save New Token
            _context.RefreshTokens.Add(newRefreshToken);

            await _context.SaveChangesAsync();

            return Ok(new
            {
                AccessToken = newAccessToken,

                RefreshToken = newRefreshToken.Token
            });



        }
    }
}
