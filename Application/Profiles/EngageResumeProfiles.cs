using Application.EngageresumeService;
using AutoMapper;
using Domain.Entity;

namespace Application.Profiles
{
    public class EngageResumeProfiles : Profile
    {
        public EngageResumeProfiles()
        {
            CreateMap<EngageResume, EngageresumeAddDto>().ReverseMap();
            CreateMap<EngageResume, EngageresumeSelectDto>().ReverseMap();
            CreateMap<EngageResume, EngageResumeResultDto>().ReverseMap();
            CreateMap<EngageResume, EngageresumeSelectConditionDto>().ReverseMap();
            CreateMap<EngageResume, EngageresumeSelectIdDto>().ReverseMap();
            CreateMap<EngageResume, EngageresumeUpStatusDto>().ReverseMap();
            CreateMap<EngageResume, EngageresumeUpdateInfoDto>().ReverseMap();
            CreateMap<EngageResume, EngageresumeSelectCheckDto>().ReverseMap();
            CreateMap<EngageResume, EngageresumeStatusDto>().ReverseMap();
        }
    }

}