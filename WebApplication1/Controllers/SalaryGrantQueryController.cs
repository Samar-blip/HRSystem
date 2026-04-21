using Application.SalaryGrantQueryService;
using Domain.Entity;
using Microsoft.AspNetCore.Mvc;

namespace WebApplication1.Controllers
{
    [ApiController]
    [Route("[controller]/[action]")]
    public class SalaryGrantQueryController : ControllerBase
    {
        private readonly ISalaryGrantQueryService _service;

        public SalaryGrantQueryController(ISalaryGrantQueryService service)
        {
            _service = service;
        }

        /// <summary>
        /// 获取已复核的薪酬发放列表
        /// </summary>
        [HttpPost]
        public FenYe<SalaryGrantQueryListDto> GetList([FromBody] SalaryGrantQueryDto query)
        {
            return _service.GetList(query);
        }
    }
}