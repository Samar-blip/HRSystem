using Domain.Repository;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Application.PositionPermissionService
{
    public class PositionPermissionService : IPositionPermissionService
    {
        private readonly IPositionPermissionRepository _permissionRepository;

        public PositionPermissionService(IPositionPermissionRepository permissionRepository)
        {
            _permissionRepository = permissionRepository;
        }

        public List<PermissionTreeNodeDto> GetPermissionTree()
        {
            var permissions = _permissionRepository.GetAllPermissions();

            // 转换为Dto
            var permissionDtos = permissions.Select(p => new PermissionTreeNodeDto
            {
                Fp_id = p.Fp_id,
                Fp_name = p.Fp_name,
                Fp_path = p.Fp_path ?? "",
                Fp_parentid = p.Fp_parentid,
                Children = new List<PermissionTreeNodeDto>()
            }).ToList();

            // 构建树形结构
            var tree = new List<PermissionTreeNodeDto>();
            var lookup = permissionDtos.ToLookup(p => p.Fp_parentid);

            foreach (var item in permissionDtos)
            {
                item.Children = lookup[item.Fp_id].ToList();
            }

            // 获取根节点（父ID为0的节点）
            tree = lookup[0].ToList();

            return tree;
        }

        public List<int> GetPermissionIdsByPositionId(int positionId)
        {
            return _permissionRepository.GetPermissionIdsByPositionId(positionId);
        }

        public int SavePositionPermissions(SavePositionPermissionsDto dto)
        {
            if (dto.PositionId <= 0)
            {
                return 0;
            }

            // 去重
            var distinctPermissionIds = dto.PermissionIds?.Distinct().ToList() ?? new List<int>();

            return _permissionRepository.SavePositionPermissions(dto.PositionId, distinctPermissionIds);
        }
    }
}
