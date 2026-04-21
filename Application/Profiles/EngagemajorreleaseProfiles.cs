using Application.EngagemajorreleaseService;
using AutoMapper;
using Domain.Entity;
namespace Application.Profiles
{
    public class EngagemajorreleaseProfiles : Profile
    {
        public EngagemajorreleaseProfiles()
        {
            CreateMap<EngageMajorRelease, EngagemajorreleaseSelectDto>().ReverseMap();
            CreateMap<EngageMajorRelease, EngagemajorreleaseAddDto>().ReverseMap();
            CreateMap<EngageMajorRelease, EngagemajorreleaseDeleteDto>().ReverseMap();
            CreateMap<EngageMajorRelease, EngagemajorreleaseUpdateDto>().ReverseMap();
            CreateMap<EngageMajorRelease, EngagemajorreleaseSelectIdDto>().ReverseMap();
        }
    }
}
