using Application.EngageInterviewService;
using AutoMapper;
using Domain.DTO;
using Domain.Entity;

namespace Application.Profiles
{
    public class EngageInterviewProfiles : Profile
    {
        public EngageInterviewProfiles()
        {
            CreateMap<EngageInterview, EngageInterviewSelctNumDto>().ReverseMap();
            CreateMap<EngageInterview, EngageInterviewAddDto>().ReverseMap();
            CreateMap<EngageInterview, EngageInterviewSelectIdDto>().ReverseMap();
            CreateMap<EngageInterview, EngageInterviewDeleteDto>().ReverseMap();
            CreateMap<EngageInterview, EngageInterviewUpdateStatusDto>().ReverseMap();
            // 在 MappingProfile 中添加
            CreateMap<EngageResume, EngageInterviewStatusInfoDto>()
                .ForMember(dest => dest.ResId, opt => opt.MapFrom(src => src.Res_id))
                .ForMember(dest => dest.HumanSex, opt => opt.MapFrom(src => src.Human_sex))
                .ForMember(dest => dest.HumanAge, opt => opt.MapFrom(src => src.Human_age))
                .ForMember(dest => dest.HumanEducatedDegree, opt => opt.MapFrom(src => src.Human_educated_degree))
                .ForMember(dest => dest.HumanCollege, opt => opt.MapFrom(src => src.Human_college))
                .ForMember(dest => dest.HumanEducatedMajor, opt => opt.MapFrom(src => src.Human_educated_major))
                .ForMember(dest => dest.PassCheckStatus, opt => opt.MapFrom(src => src.Pass_check_status))
                // ... 其他简历表字段
                .ReverseMap();
            CreateMap<EngageInterview, EngageInterviewStatusDto>().ReverseMap();
        }

    }
}
