using AuthenticationExample.Dtos.UserDtos;
using AuthenticationExample.Model;


namespace AuthenticationExample.IServices
{
    public interface ILoginServices
    {
        Task<User> ValidateUser(LoginRequest loginRequest);
    }
}
