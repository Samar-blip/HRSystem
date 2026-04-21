using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Application.PositionPermissionService
{
    public interface IPositionPermissionService
    {
        List<PermissionTreeNodeDto> GetPermissionTree();

      
        List<int> GetPermissionIdsByPositionId(int positionId);

       
        int SavePositionPermissions(SavePositionPermissionsDto dto);
    }
}
