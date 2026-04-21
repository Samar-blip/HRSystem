using Application.UsersService;
using AutoMapper;
using Domain.Entity;
namespace Application.Profiles
{
    public class UsersProfiles : Profile
    {
        public UsersProfiles()
        {
            CreateMap<Users, UsersLoginDto>().ReverseMap();
            CreateMap<Users, LoginResponseDto>().ReverseMap();
            CreateMap<Users, UsersSelectInfoDto>().ReverseMap();
        }
    }
}
