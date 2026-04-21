using Application.EngageresumeService;
using Domain.Entity;
using Microsoft.AspNetCore.Mvc;

namespace WebApplication1.Controllers
{
    [ApiController]
    [Route("[controller]/[action]")]
    public class EngageResumeController : ControllerBase
    {
        public readonly IEngageresumeService engageresumeService;
        public EngageResumeController(IEngageresumeService engageresumeService)
        {
            this.engageresumeService = engageresumeService;
        }
        /// <summary>
        /// 添加职位申请
        /// </summary>
        /// <param name="applyDto"></param>
        /// <returns></returns>
        [HttpPut]
        public int Add(EngageresumeAddDto applyDto)
        {
            return engageresumeService.Add(applyDto);
        }


        /// <summary>
        /// 查询职位申请列表
        /// </summary>
        [HttpPost]
        public FenYe<EngageresumeSelectDto> Select(EngageresumeSelectConditionDto selectConditionDto, int page = 1, int size = 1)
        {
            return engageresumeService.Select(selectConditionDto, page, size);
        }


        /// <summary>
        /// 更新审核状态
        /// </summary>
        [HttpPut]
        public IActionResult UpdateCheckStatus(short Res_id, [FromBody] EngageresumeUpStatusDto statusDto)
        {
            try
            {
                // 参数验证
                if (statusDto == null)
                {
                    return BadRequest("请求数据不能为空");
                }

                var result = engageresumeService.UpdateCheckStatus(Res_id, statusDto);

                if (result > 0)
                {
                    return Ok(result);
                }
                else
                {
                    return BadRequest("更新失败，未找到对应的简历");
                }
            }
            catch (Exception ex)
            {
                return BadRequest(ex.Message);
            }
        }
        /// <summary>
        /// 添加简历
        /// </summary>
        /// <param name="resultDto"></param>
        /// <returns></returns>
        [HttpPut]
        public int AddResume([FromBody] EngageResumeResultDto resultDto)
        {
            return engageresumeService.AddResume(resultDto);
        }
        /// <summary>
        /// 根据ID查询
        /// </summary>
        /// <param name="engageResume"></param>
        /// <param name="Res_id"></param>
        /// <returns></returns>
        [HttpPost]
        public List<EngageresumeSelectIdDto> SelectId(short Res_id)
        {
            return engageresumeService.SelectId(Res_id);
        }
        [HttpPut]
        public int UpdateResume(short Res_id, [FromBody] EngageresumeUpdateInfoDto updateDto)
        {
            return engageresumeService.UpdateResume(Res_id, updateDto);
        }
        /// <summary>
        /// 查询有效简历列表
        /// </summary>
        [HttpPost]
        public FenYe<EngageresumeSelectCheckDto> SelectCheck(int page = 1, int size = 1)
        {
            return engageresumeService.SelectCheck(page, size);
        }
        [HttpPost]
        public List<EngageresumeSelectIdDto> SelectName(string human_name)
        {
            return engageresumeService.SelectName(human_name);
        }
        [HttpPost]
        public int UpdatePassStatus(EngageresumeStatusDto statusDto)
        {
            return engageresumeService.UpdatePassStatus(statusDto);
        }
    }
}
