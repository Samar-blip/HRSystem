using Application.SalaryPaymentMethodService;
using AutoMapper;
using Domain.Entity;

namespace Application.Profiles
{
    public class SalaryPaymentMethodProfiles : Profile
    {
        public SalaryPaymentMethodProfiles()
        {
            CreateMap<HumanFile, OrgPersonDetailDto>();
        }
    }
}
