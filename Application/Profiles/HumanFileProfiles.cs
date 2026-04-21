using Application.HumanFileService;
using AutoMapper;
using Domain.Entity;

namespace Application.Profiles
{
    public class HumanFileProfiles : Profile
    {
        public HumanFileProfiles()
        {
            CreateMap<HumanFile, HumanFileSelectDto>().ReverseMap();
            CreateMap<HumanFileAddDto, HumanFile >().ReverseMap();
            CreateMap<HumanFileUpdateDto, HumanFile>().ReverseMap();
            CreateMap<HumanFile, HumanFileDetailDto>().ReverseMap();
            //CreateMap<HumanFileDig, HumanFileDigSelectDto>();
            CreateMap<HumanFile, HumanFileDig>()
               .ForMember(dest => dest.Hfd_id, opt => opt.Ignore());
        }
    }
}
