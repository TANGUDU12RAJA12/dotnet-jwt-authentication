using AuthenticationExample.Dtos.UserDtos;
using AuthenticationExample.Model;
using AutoMapper;

namespace AuthenticationExample.IServices.Services.AuthServices
{
    public class RegisterService : IRegisterServices
    {
        private readonly ApplicationDbContext _context;
        private readonly IMapper _mapper;
        public RegisterService(ApplicationDbContext context, IMapper mapper)
        {
            _context = context;
            _mapper = mapper;
        }
        public  async Task<RegisterResponse> RegisterUser(RegisterRequest request)
        {
            var user = _mapper.Map<User>(request);
            await  _context.User.AddAsync(user);
            await _context.SaveChangesAsync();
            return _mapper.Map<RegisterResponse>(user);
        }
    }
}
