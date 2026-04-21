using Domain.Entity;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Application.SalaryGrantReviewService
{
    public interface ISalaryGrantReviewService
    {
        FenYe<SalaryGrantReviewListDto> GetList(SalaryGrantReviewQueryDto query);
        SalaryGrantReviewDetailDto GetDetail(int sgrId);
        List<SalaryGrantPersonDetailDto> GetPersonList(string salaryGrantId);
        bool Check(SalaryGrantReviewCheckDto checkDto);
        bool IsMonthPaid(string firstKindId, string secondKindId, string thirdKindId, string yearMonth);
        bool HasPendingRecord(string firstKindId, string secondKindId, string thirdKindId, string yearMonth);
        bool IsMonthPaidExclude(string firstKindId, string secondKindId, string thirdKindId, string yearMonth, int? excludeSgrId);
    }
}
