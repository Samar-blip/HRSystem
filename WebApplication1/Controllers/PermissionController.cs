using Application.PositionPermissionService;
using Application.PositionService;
using Microsoft.AspNetCore.Mvc;

namespace WebApplication1.Controllers
{
    [ApiController]
    [Route("[controller]/[action]")]
    public class PermissionController : Controller
    {
        private readonly IPositionPermissionService _permissionService;

        public PermissionController(IPositionPermissionService permissionService)
        {
            _permissionService = permissionService;
        }

        /// <summary>
        /// 获取权限树
        /// </summary>
        /// <returns></returns>
        [HttpPost]
        public List<PermissionTreeNodeDto> GetPermissionTree()
        {
           return _permissionService.GetPermissionTree();
        }

       /// <summary>
       /// 根据Id获取权限
       /// </summary>
       /// <param name="positionId"></param>
       /// <returns></returns>
        [HttpPost]
        public List<int> GetPermissionIdsByPositionId(int positionId)
        {
            return _permissionService.GetPermissionIdsByPositionId(positionId);
        }

      /// <summary>
      /// 报错角色权限
      /// </summary>
      /// <param name="dto"></param>
      /// <returns></returns>
        [HttpPut]
        public int SavePositionPermissions([FromBody] SavePositionPermissionsDto dto)
        {
           return _permissionService.SavePositionPermissions(dto);
        }
    }
}