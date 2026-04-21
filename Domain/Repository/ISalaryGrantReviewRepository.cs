using Domain.Entity;
using System.Collections.Generic;

namespace Domain.Repository
{
    public interface ISalaryGrantReviewRepository
    {
        /// <summary>
        /// 获取薪酬发放列表
        /// </summary>
        List<SalaryGrant> GetSalaryGrantList(string salaryGrantId, string orgName, short? checkStatus,
            int page, int size, out int total);

        /// <summary>
        /// 根据ID获取薪酬发放信息
        /// </summary>
        SalaryGrant GetSalaryGrantById(int sgrId);

        /// <summary>
        /// 根据薪酬发放编号获取明细列表
        /// </summary>
        List<SalaryGrantDetails> GetSalaryGrantDetails(string salaryGrantId);

        /// <summary>
        /// 复核薪酬发放
        /// </summary>
        bool CheckSalaryGrant(int sgrId, short status, string checker, string checkComment);

        /// <summary>
        /// 检查当月是否已发放薪酬（已复核）
        /// </summary>
        bool IsMonthPaid(string firstKindId, string secondKindId, string thirdKindId, string yearMonth);

        /// <summary>
        /// 检查当月是否有待复核记录
        /// </summary>
        bool HasPendingRecord(string firstKindId, string secondKindId, string thirdKindId, string yearMonth);

        /// <summary>
        /// 检查当月是否已发放薪酬（已复核），排除指定记录
        /// </summary>
        bool IsMonthPaidExclude(string firstKindId, string secondKindId, string thirdKindId, string yearMonth, int? excludeSgrId);
    }
}