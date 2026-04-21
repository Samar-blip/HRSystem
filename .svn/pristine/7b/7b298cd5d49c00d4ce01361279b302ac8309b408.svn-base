using Application.PositionService;
using Microsoft.AspNetCore.Mvc;

namespace WebApplication1.Controllers
{
    [ApiController]
    [Route("[controller]/[action]")]
    public class PositionControllers : Controller
    {
        private readonly IPositionService _positionService;

        public PositionControllers(IPositionService positionService)
        {
            _positionService = positionService;
        }


        [HttpPost]
        public object GetAllPosition()
        {
            return _positionService.GetAllPosition();
        }

        /// <summary>
        /// 分页查询
        /// </summary>
        /// <param name="query"></param>
        /// <returns></returns>
        [HttpPost]
        public object GetPositionList([FromBody] PositionQueryDto query)
        {
            try
            {
                var result = _positionService.GetPositionPageList(query);
                return new { code = 200, data = result, msg = "success" };
            }
            catch (Exception ex)
            {
                return new { code = 500, msg = ex.Message };
            }
        }

        /// <summary>
        /// 添加角色
        /// </summary>
        /// <param name="dto"></param>
        /// <returns></returns>
        [HttpPost]
        public int AddPosition([FromBody] AddPositionDto dto)
        {
            return _positionService.AddPosition(dto);

        }

        /// <summary>
        /// 修改角色信息
        /// </summary>
        /// <param name="dto"></param>
        /// <returns></returns>
        [HttpPut]
        public int UpdatePosition([FromBody] UpdatePositionDto dto)
        {
            return _positionService.UpdatePosition(dto);

        }

        /// <summary>
        /// 修改角色状态
        /// </summary>
        /// <param name="dto"></param>
        /// <returns></returns>
        [HttpPut]
        public object UpdatePositionStatus([FromBody] UpdatePositionStatusDto dto)
        {
            return _positionService.UpdatePositionStatus(dto);

        }

        /// <summary>
        /// 删除角色信息
        /// </summary>
        /// <param name="id"></param>
        /// <returns></returns>
        [HttpDelete]
        public object DeletePosition(int id)
        {
            return _positionService.DeletePosition(id);
        }

        /// <summary>
        /// 根据Id
        /// </summary>
        /// <param name="id"></param>
        /// <returns></returns>
        [HttpPost]
        public PositionListDto GetPositionById(int id)
        {
            return _positionService.GetPositionById(id);
        }
    }
}