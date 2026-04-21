using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using Application.ConfigMajorService;
using AutoMapper;
using Domain.Entity;
namespace Application.Profiles
{
    public class ConfigMajorProfiles:Profile
    {
        public ConfigMajorProfiles()
        {
            CreateMap<ConfigMajor, ConfigMajorSelectDto>().ReverseMap();
            CreateMap<ConfigMajor, ConfigMajorDto>().ReverseMap();
            CreateMap<ConfigMajor, ConfigMajorAddDto>().ReverseMap();
            CreateMap<ConfigMajor, ConfigMajorDeleteDto>().ReverseMap();
        }
    }
}
