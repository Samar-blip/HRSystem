using Application.ConfigFileThirdKindService;
using Application.ConfigPublicCharService;
using AutoMapper;
using Domain.Entity;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
namespace Application.Profiles
{
    public class ConfigPublicCharProfiles:Profile
    {
        public ConfigPublicCharProfiles()
        {
            CreateMap<ConfigPublicChar, ConfigPublicCharSelectDto>().ReverseMap();
            CreateMap<ConfigPublicChar, ConfigPublicCharDeleteTitleDto>().ReverseMap();
            CreateMap<ConfigPublicChar, ConfigPublicCharAddDto>().ReverseMap();
            CreateMap<ConfigPublicChar, ConfigPublicCharDto>().ReverseMap();
        }
    }
}
