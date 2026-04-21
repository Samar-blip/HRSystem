using Domain.Entity;
using System.Collections.Generic;

namespace Domain.Repository
{
    public interface IPositionPermissionRepository
    {
        List<FunctionPermission> GetPermissionsByPositionId(int positionId);
        List<FunctionPermission> GetMenuTreeByPositionId(int positionId);
        List<FunctionPermission> GetAllPermissions();

        List<int> GetPermissionIdsByPositionId(int positionId);

        int SavePositionPermissions(int positionId, List<int> permissionIds);

        int DeletePermissionsByPositionId(int positionId);
        int AddPositionPermission(PositionPermission permission);

        int AddPositionPermissions(List<PositionPermission> permissions);
    }
}