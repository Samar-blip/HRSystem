using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using Application.HumanFileService;
using AutoMapper;
using Domain.Entity;
namespace Application.Profiles
{
    public class HumanFileDigProfiles:Profile
    {
        public HumanFileDigProfiles()
        {
            CreateMap<HumanFile, HumanFileDigSelectDto>().ReverseMap();
        }
    }
}
