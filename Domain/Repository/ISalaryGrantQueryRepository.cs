using Domain.Entity;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Domain.Repository
{
    public interface ISalaryGrantQueryRepository
    {
        /// <summary>
        /// 获取已复核的薪酬发放列表（支持模糊查询和时间范围）
        /// </summary>
        List<SalaryGrant> GetCheckedSalaryGrantList(
            string salaryGrantId,
            string keyword,
            string startTime,
            string endTime,
            int page,
            int size,
            out int total);
    }
}
