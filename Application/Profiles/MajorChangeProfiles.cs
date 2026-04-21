using Application.MajorChangeService;
using AutoMapper;
using Domain.Entity;

namespace Application.Profiles
{
    public class MajorChangeProfiles : Profile
    {
        public MajorChangeProfiles()
        {
            CreateMap<MajorChange, MajorChangeAddDto>().ReverseMap();
            CreateMap<MajorChange, MajorChangeSelectDto>().ReverseMap();
            CreateMap<MajorChange, MajorChangeUpdateDto>().ReverseMap();
        }
    }
}
