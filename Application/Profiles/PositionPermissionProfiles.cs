using Application.ConfigFileFirstKindService;
using Application.PositionPermissionService;
using AutoMapper;
using Domain.Entity;
namespace Application.Profiles
{
    public class PositionPermissionProfiles : Profile
    {
        public PositionPermissionProfiles()
        {
            CreateMap<PositionPermission, PermissionTreeNodeDto>().ReverseMap();
            CreateMap<PositionPermission, PositionPermissionDto>().ReverseMap();
            CreateMap<PositionPermission, SavePositionPermissionsDto>().ReverseMap();
        }
    }
}
