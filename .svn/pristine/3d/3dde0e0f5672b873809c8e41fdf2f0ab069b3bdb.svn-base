using Domain.Entity;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Domain.Repository
{
    public interface ISalaryPaymentMethodRepository
    {
        /// <summary>
        /// 获取一级机构薪酬统计
        /// </summary>
        List<SalaryStatisticsResult> GetFirstKindStatistics();

        /// <summary>
        /// 获取二级机构薪酬统计
        /// </summary>
        List<SalaryStatisticsResult> GetSecondKindStatistics();

        /// <summary>
        /// 获取三级机构薪酬统计
        /// </summary>
        List<SalaryStatisticsResult> GetThirdKindStatistics();

        /// <summary>
        /// 根据一级机构ID获取人员列表
        /// </summary>
        List<HumanFile> GetHumanFilesByFirstKindId(string firstKindId);

        /// <summary>
        /// 根据二级机构ID获取人员列表
        /// </summary>
        List<HumanFile> GetHumanFilesBySecondKindId(string secondKindId);

        /// <summary>
        /// 根据三级机构ID获取人员列表
        /// </summary>
        List<HumanFile> GetHumanFilesByThirdKindId(string thirdKindId);

        /// <summary>
        /// 根据机构级别和ID获取机构名称
        /// </summary>
        string GetOrgNameByLevelAndId(string level, string orgId);

        /// <summary>
        /// 获取所有一级机构
        /// </summary>
        List<ConfigFileFirstKind> GetAllFirstKind();

        /// <summary>
        /// 根据一级机构ID获取二级机构
        /// </summary>
        List<ConfigFileSecondKind> GetSecondKindByFirstId(string firstKindId);

        /// <summary>
        /// 根据二级机构ID获取三级机构
        /// </summary>
        List<ConfigFileThirdKind> GetThirdKindBySecondId(string secondKindId);

        /// <summary>
        /// 根据机构信息获取人员列表
        /// </summary>
        List<HumanFile> GetPersonListByOrg(string level, string orgId, string firstKindId, string secondKindId, string thirdKindId);

        /// <summary>
        /// 获取薪酬项目列表
        /// </summary>
        List<ConfigPublicChar> GetSalaryItems();


        /// <summary>
        /// 获取机构名称
        /// </summary>
        string GetOrgName(string level, string orgId, string firstKindId, string secondKindId, string thirdKindId);
    }

    /// <summary>
    /// 薪酬统计结果
    /// </summary>
    public class SalaryStatisticsResult
    {
        public string OrgId { get; set; }
        public string OrgName { get; set; }
        public string FirstKindId { get; set; }
        public string SecondKindId { get; set; }
        public string ThirdKindId { get; set; }
        public int PersonCount { get; set; }
        public decimal? TotalSalary { get; set; }
        public decimal? TotalPaidSalary { get; set; }
    }
}