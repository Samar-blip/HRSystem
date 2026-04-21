// WebApplication1/Controllers/SalaryPaymentMethodController.cs
using Application.SalaryPaymentMethodService;
using Domain.Entity;
using Microsoft.AspNetCore.Mvc;
using System.Collections.Generic;

namespace WebApplication1.Controllers
{
    [ApiController]
    [Route("[controller]/[action]")]
    public class SalaryPaymentMethodController : ControllerBase
    {
        private readonly ISalaryPaymentMethodService _service;

        public SalaryPaymentMethodController(ISalaryPaymentMethodService service)
        {
            _service = service;
        }

        /// <summary>
        /// 获取薪酬发放方式分页数据
        /// </summary>
        [HttpPost]
        public FenYe<SalaryPaymentMethodResultDto> GetSalaryStatistics([FromBody] SalaryPaymentMethodQueryDto query)
        {
            return _service.GetSalaryStatistics(query);
        }

        /// <summary>
        /// 获取机构人员分页数据
        /// </summary>
        [HttpPost]
        public FenYe<OrgPersonDetailDto> GetOrgPersonList([FromBody] OrgPersonQueryDto query)
        {
            return _service.GetOrgPersonList(query);
        }

        /// <summary>
        /// 获取一级机构下拉列表
        /// </summary>
        [HttpPost]
        public List<FirstKindSelectDto> GetFirstKindSelect()
        {
            return _service.GetFirstKindSelect();
        }

        /// <summary>
        /// 根据一级机构获取二级机构下拉列表
        /// </summary>
        [HttpPost]
        public List<SecondKindSelectDto> GetSecondKindSelect([FromBody] string firstKindId)
        {
            return _service.GetSecondKindSelect(firstKindId);
        }

        /// <summary>
        /// 根据二级机构获取三级机构下拉列表
        /// </summary>
        [HttpPost]
        public List<ThirdKindSelectDto> GetThirdKindSelect([FromBody] string secondKindId)
        {
            return _service.GetThirdKindSelect(secondKindId);
        }
        /// <summary>
        /// 获取薪酬发放登记详情
        /// </summary>
        [HttpPost]
        public SalaryRegisterDetailDto GetSalaryDetail([FromBody] SalaryRegisterQueryDto query)
        {
            return _service.GetSalaryDetail(query);
        }

        /// <summary>
        /// 提交薪酬发放登记
        /// </summary>
        [HttpPost]
        public bool Submit([FromBody] SalaryRegisterSubmitDto submitDto)
        {
            return _service.SubmitRegister(submitDto);
        }
        /// <summary>
        /// 获取人员详情
        /// </summary>
        [HttpPost]
        public OrgPersonDetailDto GetOrgPersonDetail([FromQuery] string humanId)
        {
            return _service.GetOrgPersonDetail(humanId);
        }
        /// <summary>
        /// 获取薪酬项目列表
        /// </summary>
        [HttpPost]
        public List<SalaryItemDto> GetSalaryItems()
        {
            return _service.GetSalaryItems();
        }
    }
}