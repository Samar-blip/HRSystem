using Application.ConfigFileFirstKindService;
using Application.PositionService;
using AutoMapper;
using Domain.Entity;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
namespace Application.Profiles
{
    public class PositionProfiles:Profile
    {
        public PositionProfiles()
        {
            CreateMap<Position, UpdatePositionStatusDto>().ReverseMap();
            CreateMap<Position, UpdatePositionDto>().ReverseMap();
            CreateMap<Position, AddPositionDto>().ReverseMap();
            CreateMap<Position, PositionQueryDto>().ReverseMap();
            CreateMap<Position, PositionListDto>().ReverseMap();
        }
    }
}
