using Application.ConfigMajorKindService;
using Application.ConfigPublicCharService;
using Application.UsersService;
using AutoMapper;
using Domain.Entity;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
namespace Application.Profiles
{
    public class ConfigMajorKindProfiles:Profile
    {
        public ConfigMajorKindProfiles()
        {
            CreateMap<ConfigMajorKind, ConfigMajorKindSelectDto>().ReverseMap();
            CreateMap<ConfigMajorKind, ConfigMajorKindAddDto>().ReverseMap();
            CreateMap<ConfigMajorKind, ConfigMajorKindDeleteDto>().ReverseMap();
        }
    }
}
