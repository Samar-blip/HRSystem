// WebApplication1/Controllers/SalaryGrantReviewController.cs
using Application.SalaryGrantReviewService;
using Domain.Entity;
using Microsoft.AspNetCore.Mvc;
using System.Collections.Generic;

namespace WebApplication1.Controllers
{
    [ApiController]
    [Route("[controller]/[action]")]
    public class SalaryGrantReviewController : ControllerBase
    {
        private readonly ISalaryGrantReviewService _service;

        public SalaryGrantReviewController(ISalaryGrantReviewService service)
        {
            _service = service;
        }

        [HttpPost]
        public FenYe<SalaryGrantReviewListDto> GetList([FromBody] SalaryGrantReviewQueryDto query)
        {
            return _service.GetList(query);
        }

        [HttpPost]
        public SalaryGrantReviewDetailDto GetDetail([FromQuery] int sgrId)
        {
            return _service.GetDetail(sgrId);
        }

        [HttpPost]
        public List<SalaryGrantPersonDetailDto> GetPersonList([FromQuery] string salaryGrantId)
        {
            return _service.GetPersonList(salaryGrantId);
        }

        [HttpPost]
        public bool Check([FromBody] SalaryGrantReviewCheckDto checkDto)
        {
            return _service.Check(checkDto);
        }

        [HttpPost]
        public bool IsMonthPaid([FromBody] MonthPaidQueryDto query)
        {
            return _service.IsMonthPaid(query.FirstKindId, query.SecondKindId, query.ThirdKindId, query.YearMonth);
        }

        [HttpPost]
        public bool HasPendingRecord([FromBody] MonthPaidQueryDto query)
        {
            return _service.HasPendingRecord(query.FirstKindId, query.SecondKindId, query.ThirdKindId, query.YearMonth);
        }

        [HttpPost]
        public bool IsMonthPaidExclude([FromBody] MonthPaidExcludeQueryDto query)
        {
            return _service.IsMonthPaidExclude(query.FirstKindId, query.SecondKindId, query.ThirdKindId, query.YearMonth, query.ExcludeSgrId);
        }
    }

    public class MonthPaidQueryDto
    {
        public string FirstKindId { get; set; }
        public string SecondKindId { get; set; }
        public string ThirdKindId { get; set; }
        public string YearMonth { get; set; }
    }

    public class MonthPaidExcludeQueryDto
    {
        public string FirstKindId { get; set; }
        public string SecondKindId { get; set; }
        public string ThirdKindId { get; set; }
        public string YearMonth { get; set; }
        public int? ExcludeSgrId { get; set; }
    }
}