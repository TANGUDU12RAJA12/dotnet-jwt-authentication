using AuthenticationExample.Dtos.UserDtos;
using AuthenticationExample.Model;
using AutoMapper;
using Microsoft.EntityFrameworkCore;

namespace AuthenticationExample.IServices.Services.AuthServices
{
    public class loginService : ILoginServices
    {

        private readonly ApplicationDbContext _context;
        private readonly IMapper _mapper;
        public loginService(ApplicationDbContext context, IMapper mapper)
        {
            _context = context;
            _mapper = mapper;
        }
        public async Task<User> ValidateUser(LoginRequest loginRequest)
        {
            if (loginRequest == null || string.IsNullOrEmpty(loginRequest.Email) || string.IsNullOrEmpty(loginRequest.Password))
            {
                throw new Exception("Email and Password are required.");
            }
            var user = await _context.User.FirstOrDefaultAsync(x => x.Email == loginRequest.Email && x.Password == loginRequest.Password);
            if (user == null)
            {
                throw new Exception("Invalid email or password");

            }
            else
            {
                return user;
            }
        }
    }
}
