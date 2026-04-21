using Application.PositionPermissionService;
using Application.PositionService;
using Domain.Entity;
using Domain.Repository;

namespace Service
{
    public class PositionService : IPositionService
    {
        private readonly IPositionRepository _positionRepository;
        private readonly IPositionPermissionService _permissionService;

        public PositionService(IPositionRepository positionRepository, IPositionPermissionService permissionService)
        {
            _positionRepository = positionRepository;
            _permissionService = permissionService;
        }

        public object GetAllPosition()
        {
            var positions = _positionRepository.GetAllPosition();
            return positions.Select(p => new
            {
                p.P_id,
                p.P_name,
                p.P_status
            }).ToList();
        }

        public PositionListDto GetPositionById(int positionId)
        {
            var position = _positionRepository.GetPositionById(positionId);
            if (position == null)
            {
                return null;
            }

            return new PositionListDto
            {
                P_id = position.P_id,
                P_name = position.P_name,
                P_description = position.P_description ?? "",
                P_status = position.P_status
            };
        }

        public FenYe<PositionListDto> GetPositionPageList(PositionQueryDto query)
        {
            var list = _positionRepository.GetPositionPageList(
                query.Page,
                query.PageSize,
                query.P_name,
                query.P_status,
                out int total
            );

            var dtoList = list.Select(p => new PositionListDto
            {
                P_id = p.P_id,
                P_name = p.P_name,
                P_description = p.P_description ?? "",
                P_status = p.P_status
            }).ToList();

            return new FenYe<PositionListDto>
            {
                Total = total,
                Data = dtoList
            };
        }

        public int AddPosition(AddPositionDto dto)
        {
            var exists = _positionRepository.CheckPositionNameExists(dto.P_name);
            if (exists) return 0;

            var position = new Position
            {
                P_name = dto.P_name,
                P_description = dto.P_description,
                P_status = dto.P_status
            };

            var newPositionId = _positionRepository.AddPosition(position);

            // 保存权限
            if (newPositionId > 0 && dto.PermissionIds != null && dto.PermissionIds.Count > 0)
            {
                _permissionService.SavePositionPermissions(new SavePositionPermissionsDto
                {
                    PositionId = newPositionId,  // 使用新增的角色ID
                    PermissionIds = dto.PermissionIds
                });
            }

            return newPositionId > 0 ? 1 : 0;  // 返回1表示成功，0表示失败
        }

        public int UpdatePosition(UpdatePositionDto dto)
        {
            var exists = _positionRepository.CheckPositionNameExists(dto.P_name, dto.P_id);
            if (exists) return 0;

            var position = new Position
            {
                P_id = dto.P_id,
                P_name = dto.P_name,
                P_description = dto.P_description,
                P_status = dto.P_status
            };

            var result = _positionRepository.UpdatePosition(position);

            // 新增：保存权限
            if (result == 1 && dto.PermissionIds != null)
            {
                _permissionService.SavePositionPermissions(new SavePositionPermissionsDto
                {
                    PositionId = dto.P_id,
                    PermissionIds = dto.PermissionIds
                });
            }

            return result;
        }

        public int UpdatePositionStatus(UpdatePositionStatusDto dto)
        {
            return _positionRepository.UpdatePositionStatus(dto.P_id, dto.P_status);
        }

        public int DeletePosition(int positionId)
        {
            // 检查角色下是否有用户
            var hasUsers = _positionRepository.CheckPositionHasUsers(positionId);
            if (hasUsers)
            {
                return -1; // 有用户无法删除
            }

            return _positionRepository.DeletePosition(positionId);
        }
    }
}