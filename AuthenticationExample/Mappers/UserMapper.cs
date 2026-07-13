using AuthenticationExample.Dtos.UserDtos;
using AuthenticationExample.Model;
using AutoMapper;


namespace AuthenticationExample.Mappers
{
    public class UserMapper : Profile
    {
        public UserMapper()
        {
            CreateMap<RegisterRequest, User>().ReverseMap();
            CreateMap<User , RegisterResponse>().ReverseMap();

            CreateMap<LoginRequest, User>().ReverseMap();
            
        }
    }
}
