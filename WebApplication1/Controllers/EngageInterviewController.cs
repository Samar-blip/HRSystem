using Application.EngageInterviewService;
using Domain.DTO;
using Domain.Entity;
using Microsoft.AspNetCore.Mvc;

namespace WebApplication1.Controllers
{
    [ApiController]
    [Route("[controller]/[action]")]
    public class EngageInterviewController : Controller
    {
        public readonly IEngageInterviewServices _interviewServices;
        public EngageInterviewController(IEngageInterviewServices interviewServices)
        {
            _interviewServices = interviewServices;
        }
        /// <summary>
        /// 面试次数
        /// </summary>
        /// <param name="Ein_id"></param>
        /// <returns></returns>
        [HttpPost]
        public List<EngageInterviewSelctNumDto> SelectNum(short Ein_id)
        {
            return _interviewServices.SelctNum(Ein_id);
        }
        /// <summary>
        /// 添加面试
        /// </summary>
        /// <param name="addDto"></param>
        /// <returns></returns>
        [HttpPost]
        public int Add(EngageInterviewAddDto addDto)
        {
            return _interviewServices.Add(addDto);
        }
        /// <summary>
        /// 分页面试筛选
        /// </summary>
        /// <param name="Interview_status"></param>
        /// <param name="pageIndex"></param>
        /// <param name="pageSize"></param>
        /// <returns></returns>
        [HttpPost]
        public FenYe<EngageInterviewSelctNumDto> SelectStatus(short Interview_status, int pageIndex, int pageSize)
        {
            return _interviewServices.SelectStatus(Interview_status, pageIndex, pageSize);

        }
        [HttpPost]
        public int Delete(EngageInterviewDeleteDto deleteDto)
        {
            return _interviewServices.Delete(deleteDto);
        }
        [HttpPut]
        public int Update(EngageInterviewUpdateStatusDto statusDto)
        {
            return _interviewServices.Update(statusDto);

        }
        [HttpPost]
        public FenYe<EngageInterviewReviewStatusDto> SelectReviewStatus(short PassCheckStatus, int pageIndex, int pageSize)
        {

            var result = _interviewServices.SelectReviewStatus(PassCheckStatus, pageIndex, pageSize);
            return result;
        }
        [HttpPost]
        public IActionResult SelectStatusInfo([FromQuery] short Check_status = 3, [FromQuery] int pageIndex = 1, [FromQuery] int pageSize = 10)
        {
            try
            {
                var result = _interviewServices.SelectStatusInfo(Check_status, pageIndex, pageSize);
                return Ok(new
                {
                    code = 200,
                    message = "success",
                    data = result
                });
            }
            catch (System.Exception ex)
            {
                return Ok(new
                {
                    code = 500,
                    message = ex.Message,
                    data = new FenYe<EngageInterviewStatusInfoDto>
                    {
                        Data = new System.Collections.Generic.List<EngageInterviewStatusInfoDto>(),
                        Total = 0
                    }
                });
            }
        }
        [HttpGet("detail/{einId}")]
        public IActionResult GetDetail(short einId)
        {
            try
            {
                var result = _interviewServices.GetDetailById(einId);

                if (result == null)
                {
                    return Ok(new
                    {
                        code = 404,
                        message = "数据不存在",
                        data = (object)null
                    });
                }

                return Ok(new
                {
                    code = 200,
                    message = "查询成功",
                    data = result
                });
            }
            catch (Exception ex)
            {
                return StatusCode(500, new
                {
                    code = 500,
                    message = $"查询失败：{ex.Message}"
                });
            }
        }

    }
}
