using AuthenticationExample.Dtos.UserDtos;

namespace AuthenticationExample.IServices
{
    public interface IRegisterServices
    {
        Task<RegisterResponse> RegisterUser(RegisterRequest request);  

    }
}
