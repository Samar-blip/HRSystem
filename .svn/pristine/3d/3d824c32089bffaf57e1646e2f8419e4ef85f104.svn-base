using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using Application.SalaryStandardService;
using AutoMapper;
using Domain.Entity;
namespace Application.Profiles
{
    public class SalaryStandardProfile:Profile
    {
        public SalaryStandardProfile()
        {
            CreateMap<SalaryStandard, SalaryStandardDto>().ReverseMap();
            CreateMap<SalaryStandard, SalaryStandardAddDto>().ReverseMap();
            CreateMap<SalaryStandard, SalaryStandardUpdateDto>().ReverseMap();
            CreateMap<SalaryStandard, SalaryStandardSelectDto>().ReverseMap();
            CreateMap<SalaryStandard, SalaryStandardDetailDto>();
            CreateMap<SalaryStandardDetails, SalaryStandardDetailsDto>()
                  .ForMember(dest => dest.Item_name, opt => opt.MapFrom(src => src.Item_name))
                  .ForMember(dest => dest.Salary, opt => opt.MapFrom(src => src.Salary));

            // 添加反向映射，用于接收前端数据
            CreateMap<SalaryStandardDetailsDto, SalaryStandardDetails>()
                .ForMember(dest => dest.Item_id, opt => opt.Ignore()) // Item_id 由后端生成
                .ForMember(dest => dest.Sdt_id, opt => opt.Ignore())
                .ForMember(dest => dest.Standard_id, opt => opt.Ignore())
                .ForMember(dest => dest.Standard_name, opt => opt.Ignore());
        }
    }
}
