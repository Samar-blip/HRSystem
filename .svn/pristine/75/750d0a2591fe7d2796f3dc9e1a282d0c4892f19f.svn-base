using Application.ConfigFileFirstKindService;
using Application.ConfigFileSecondKindService;
using AutoMapper;
using Domain.Entity;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
namespace Application.Profiles
{
    public class ConfigFileSecondKindProfiles : Profile
    {
        public ConfigFileSecondKindProfiles()
        {
            CreateMap<ConfigFileSecondKind, ConfigFileSecondKindSelectDto>().ReverseMap();
            CreateMap<ConfigFileSecondKind, ConfigFileSecondKindDto>().ReverseMap();
            CreateMap<ConfigFileSecondKind, ConfigFileSecondKindAddDto>().ReverseMap();
            CreateMap<ConfigFileSecondKind, ConfigFileSecondKindUpdateDto>().ReverseMap();
        }
    }
}
