using Application.ConfigFileFirstKindService;
using AutoMapper;
using Domain.Entity;

namespace Application.Profiles
{
    public class ConfigFileFirstKindProfiles:Profile
    {
        public ConfigFileFirstKindProfiles()
        {
            CreateMap<ConfigFileFirstKind, ConfigFileFirstKindSelectDto>().ReverseMap();
            CreateMap<ConfigFileFirstKind, ConfigFileFirstKindAddDto>().ReverseMap();
            CreateMap<ConfigFileFirstKind, ConfigFileFirstKindUpdateDto>().ReverseMap();
            CreateMap<ConfigFileFirstKind, ConfigFileFirstKindDto>().ReverseMap();
        }
    }
}
