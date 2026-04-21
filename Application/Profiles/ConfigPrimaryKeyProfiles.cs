using Application.ConfigPrimaryKeyService;
using AutoMapper;
using Domain.Entity;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Application.Profiles
{
    public class ConfigPrimaryKeyProfiles:Profile
    {

        public ConfigPrimaryKeyProfiles()
        {
            CreateMap<ConfigPrimaryKey, ConfigPrimaryKeyDto>().ReverseMap();
            CreateMap<ConfigPrimaryKey, ConfigPrimaryKeyAddDto>().ReverseMap();
            CreateMap<ConfigPrimaryKey, ConfigPrimaryKeyUpdateDto>().ReverseMap();
        }
    }
}
