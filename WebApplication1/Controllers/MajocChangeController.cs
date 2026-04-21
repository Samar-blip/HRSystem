using Application.MajorChangeService;
using Domain.Entity;
using Microsoft.AspNetCore.Mvc;

namespace WebApplication1.Controllers
{

    [Route("[controller]/[action]")]
    public class MajocChangeController : Controller
    {
        private IMajorChangeServices _service;
        public MajocChangeController(IMajorChangeServices service)
        {
            _service = service;
        }
        /// <summary>
        /// 添加审核
        /// </summary>
        /// <param name="addDto"></param>
        /// <returns></returns>
        [HttpPost]
        public int Add([FromBody] MajorChangeAddDto addDto)
        {
            return _service.Add(addDto);
        }

        /// <summary>
        /// 查询全部申请信息
        /// </summary>
        /// <param name="PageSize"></param>
        /// <param name="PageNum"></param>
        /// <returns></returns>
        [HttpPost]
        public FenYe<MajorChangeSelectDto> SelectAll(int PageSize, int PageNum)
        {
            return _service.SelectAll(PageSize, PageNum);
        }
        /// <summary>
        /// 修改通过
        /// </summary>
        /// <param name="updateDto"></param>
        /// <returns></returns>
        [HttpPost]
        public int Update([FromBody] MajorChangeUpdateDto updateDto)
        {
            return _service.Update(updateDto);
        }
        /// <summary>
        /// 条件查询
        /// </summary>
        /// <param name="first_kind_id"></param>
        /// <param name="first_kind_name"></param>
        /// <param name="second_kind_id"></param>
        /// <param name="second_kind_name"></param>
        /// <param name="third_kind_id"></param>
        /// <param name="third_kind_name"></param>
        /// <param name="major_kind_id"></param>
        /// <param name="major_kind_name"></param>
        /// <param name="major_id"></param>
        /// <param name="major_name"></param>
        /// <param name="startDate"></param>
        /// <param name="endDate"></param>
        /// <param name="pageNum"></param>
        /// <param name="pageSize"></param>
        /// <returns></returns>
        [HttpPost]
        public IActionResult Query(
          [FromQuery] string newFirstKindId,
          [FromQuery] string newFirstKindName,
          [FromQuery] string newSecondKindId,
          [FromQuery] string newSecondKindName,
          [FromQuery] string newThirdKindId,
          [FromQuery] string newThirdKindName,
          [FromQuery] string newMajorKindId,
          [FromQuery] string newMajorKindName,
          [FromQuery] string newMajorId,
          [FromQuery] string newMajorName,
          [FromQuery] DateTime? startDate,
          [FromQuery] DateTime? endDate,
          [FromQuery] int pageNum = 1,
          [FromQuery] int pageSize = 10)
        {
            var result = _service.Query(
                newFirstKindId, newFirstKindName,
                newSecondKindId, newSecondKindName,
                newThirdKindId, newThirdKindName,
                newMajorKindId, newMajorKindName,
                newMajorId, newMajorName,
                startDate, endDate,
                pageNum, pageSize);

            return Ok(result);
        }

        /// <summary>
        /// 根据Id查信息
        /// </summary>
        /// <param name="id"></param>
        /// <returns></returns>
        [HttpPost]
        public IActionResult GetById(int id)
        {
            var result = _service.GetById(id);
            if (result != null)
            {
                return Ok(new { code = 200, data = result });
            }
            return Ok(new { code = 404, msg = "记录不存在" });
        }
    }
}
