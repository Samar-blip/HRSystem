// EFCore/Repositorys/SalaryPaymentMethodRepositorys.cs
using Domain.Entity;
using Domain.Repository;
using SqlCore;
using System.Collections.Generic;
using System.Linq;

namespace EFCore.Repositorys
{
    public class SalaryPaymentMethodRepositorys : ISalaryPaymentMethodRepository
    {
        private readonly SqlSugarUsersContext _context;

        public SalaryPaymentMethodRepositorys(SqlSugarUsersContext context)
        {
            _context = context;
        }

        /// <summary>
        /// 获取一级机构薪酬统计
        /// </summary>
        public List<SalaryStatisticsResult> GetFirstKindStatistics()
        {
            var result = new List<SalaryStatisticsResult>();

            var firstKinds = _context.sqlSugarClient.Queryable<ConfigFileFirstKind>()
                .ToList();

            foreach (var firstKind in firstKinds)
            {
                var humanFiles = _context.sqlSugarClient.Queryable<HumanFile>()
                    .Where(x => x.First_kind_id == firstKind.First_kind_id && x.Human_file_status == true)
                    .ToList();

                var statistics = new SalaryStatisticsResult
                {
                    OrgId = firstKind.Ffk_id.ToString(),
                    OrgName = firstKind.First_kind_name,
                    FirstKindId = firstKind.First_kind_id,
                    PersonCount = humanFiles.Count,
                    TotalSalary = humanFiles.Sum(x => x.Salary_sum) ?? 0,
                    TotalPaidSalary = humanFiles.Sum(x => x.Paid_salary_sum) ?? 0
                };

                result.Add(statistics);
            }

            return result.Where(x => x.PersonCount > 0).ToList();
        }

        /// <summary>
        /// 获取二级机构薪酬统计
        /// </summary>
        public List<SalaryStatisticsResult> GetSecondKindStatistics()
        {
            var result = new List<SalaryStatisticsResult>();

            var secondKinds = _context.sqlSugarClient.Queryable<ConfigFileSecondKind>()
                .ToList();

            foreach (var secondKind in secondKinds)
            {
                // 修复：同时匹配一级和二级机构ID
                var humanFiles = _context.sqlSugarClient.Queryable<HumanFile>()
                    .Where(x => x.First_kind_id == secondKind.First_kind_id
                             && x.Second_kind_id == secondKind.Second_kind_id
                             && x.Human_file_status == true)
                    .ToList();

                var statistics = new SalaryStatisticsResult
                {
                    OrgId = secondKind.Fsk_id.ToString(),
                    OrgName = secondKind.First_kind_name + " - " + secondKind.Second_kind_name,
                    FirstKindId = secondKind.First_kind_id,
                    SecondKindId = secondKind.Second_kind_id,
                    PersonCount = humanFiles.Count,
                    TotalSalary = humanFiles.Sum(x => x.Salary_sum) ?? 0,
                    TotalPaidSalary = humanFiles.Sum(x => x.Paid_salary_sum) ?? 0
                };

                result.Add(statistics);
            }

            return result.Where(x => x.PersonCount > 0).ToList();
        }

        /// <summary>
        /// 获取三级机构薪酬统计
        /// </summary>
        public List<SalaryStatisticsResult> GetThirdKindStatistics()
        {
            var result = new List<SalaryStatisticsResult>();

            var thirdKinds = _context.sqlSugarClient.Queryable<ConfigFileThirdKind>()
                .ToList();

            foreach (var thirdKind in thirdKinds)
            {
                // 修复：同时匹配一级、二级、三级机构ID
                var humanFiles = _context.sqlSugarClient.Queryable<HumanFile>()
                    .Where(x => x.First_kind_id == thirdKind.First_kind_id
                             && x.Second_kind_id == thirdKind.Second_kind_id
                             && x.Third_kind_id == thirdKind.Third_kind_id
                             && x.Human_file_status == true)
                    .ToList();

                var statistics = new SalaryStatisticsResult
                {
                    OrgId = thirdKind.Ftk_id.ToString(),
                    OrgName = thirdKind.First_kind_name + " - " + thirdKind.Second_kind_name + " - " + thirdKind.Third_kind_name,
                    FirstKindId = thirdKind.First_kind_id,
                    SecondKindId = thirdKind.Second_kind_id,
                    ThirdKindId = thirdKind.Third_kind_id,
                    PersonCount = humanFiles.Count,
                    TotalSalary = humanFiles.Sum(x => x.Salary_sum) ?? 0,
                    TotalPaidSalary = humanFiles.Sum(x => x.Paid_salary_sum) ?? 0
                };

                result.Add(statistics);
            }

            return result.Where(x => x.PersonCount > 0).ToList();
        }

        /// <summary>
        /// 根据一级机构ID获取人员列表
        /// </summary>
        public List<HumanFile> GetHumanFilesByFirstKindId(string firstKindId)
        {
            if (!short.TryParse(firstKindId, out short fkId))
            {
                return new List<HumanFile>();
            }

            var firstKind = _context.sqlSugarClient.Queryable<ConfigFileFirstKind>()
                .First(x => x.Ffk_id == fkId);

            if (firstKind == null)
            {
                return new List<HumanFile>();
            }

            return _context.sqlSugarClient.Queryable<HumanFile>()
                .Where(x => x.First_kind_id == firstKind.First_kind_id && x.Human_file_status == true)
                .ToList();
        }

        /// <summary>
        /// 根据二级机构ID获取人员列表
        /// </summary>
        public List<HumanFile> GetHumanFilesBySecondKindId(string secondKindId)
        {
            if (!short.TryParse(secondKindId, out short skId))
            {
                return new List<HumanFile>();
            }

            var secondKind = _context.sqlSugarClient.Queryable<ConfigFileSecondKind>()
                .First(x => x.Fsk_id == skId);

            if (secondKind == null)
            {
                return new List<HumanFile>();
            }

            // 修复：同时匹配一级和二级机构ID
            return _context.sqlSugarClient.Queryable<HumanFile>()
                .Where(x => x.First_kind_id == secondKind.First_kind_id
                         && x.Second_kind_id == secondKind.Second_kind_id
                         && x.Human_file_status == true)
                .ToList();
        }

        /// <summary>
        /// 根据三级机构ID获取人员列表
        /// </summary>
        public List<HumanFile> GetHumanFilesByThirdKindId(string thirdKindId)
        {
            if (!short.TryParse(thirdKindId, out short tkId))
            {
                return new List<HumanFile>();
            }

            var thirdKind = _context.sqlSugarClient.Queryable<ConfigFileThirdKind>()
                .First(x => x.Ftk_id == tkId);

            if (thirdKind == null)
            {
                return new List<HumanFile>();
            }

            // 修复：同时匹配一级、二级、三级机构ID
            return _context.sqlSugarClient.Queryable<HumanFile>()
                .Where(x => x.First_kind_id == thirdKind.First_kind_id
                         && x.Second_kind_id == thirdKind.Second_kind_id
                         && x.Third_kind_id == thirdKind.Third_kind_id
                         && x.Human_file_status == true)
                .ToList();
        }

        /// <summary>
        /// 根据机构级别和ID获取机构名称
        /// </summary>
        public string GetOrgNameByLevelAndId(string level, string orgId)
        {
            if (!short.TryParse(orgId, out short id))
            {
                return "";
            }

            switch (level?.ToLower())
            {
                case "level1":
                    var firstKind = _context.sqlSugarClient.Queryable<ConfigFileFirstKind>()
                        .First(x => x.Ffk_id == id);
                    return firstKind?.First_kind_name ?? "";
                case "level2":
                    var secondKind = _context.sqlSugarClient.Queryable<ConfigFileSecondKind>()
                        .First(x => x.Fsk_id == id);
                    return secondKind != null ? secondKind.First_kind_name + " - " + secondKind.Second_kind_name : "";
                case "level3":
                    var thirdKind = _context.sqlSugarClient.Queryable<ConfigFileThirdKind>()
                        .First(x => x.Ftk_id == id);
                    return thirdKind != null ? thirdKind.First_kind_name + " - " + thirdKind.Second_kind_name + " - " + thirdKind.Third_kind_name : "";
                default:
                    return "";
            }
        }

        /// <summary>
        /// 获取所有一级机构
        /// </summary>
        public List<ConfigFileFirstKind> GetAllFirstKind()
        {
            return _context.sqlSugarClient.Queryable<ConfigFileFirstKind>()
                .ToList();
        }

        /// <summary>
        /// 根据一级机构ID获取二级机构
        /// </summary>
        public List<ConfigFileSecondKind> GetSecondKindByFirstId(string firstKindId)
        {
            return _context.sqlSugarClient.Queryable<ConfigFileSecondKind>()
                .Where(x => x.First_kind_id == firstKindId)
                .ToList();
        }

        /// <summary>
        /// 根据二级机构ID获取三级机构
        /// </summary>
        public List<ConfigFileThirdKind> GetThirdKindBySecondId(string secondKindId)
        {
            return _context.sqlSugarClient.Queryable<ConfigFileThirdKind>()
                .Where(x => x.Second_kind_id == secondKindId)
                .ToList();
        }
        /// <summary>
        /// 根据机构信息获取人员列表
        /// </summary>
        public List<HumanFile> GetPersonListByOrg(string level, string orgId, string firstKindId, string secondKindId, string thirdKindId)
        {
            var query = _context.sqlSugarClient.Queryable<HumanFile>()
                .Where(x => x.Human_file_status == true );
                //.Where(x => x.Human_file_status == true && x.Check_status == 1);

            // 根据 level 决定查询条件
            if (!string.IsNullOrEmpty(firstKindId))
            {
                query = query.Where(x => x.First_kind_id == firstKindId);
            }

            if (!string.IsNullOrEmpty(secondKindId))
            {
                query = query.Where(x => x.Second_kind_id == secondKindId);
            }

            if (!string.IsNullOrEmpty(thirdKindId))
            {
                query = query.Where(x => x.Third_kind_id == thirdKindId);
            }

            var result = query.ToList();
            Console.WriteLine($"GetPersonListByOrg 查询结果数量: {result.Count}");
            return result;
        }

        /// <summary>
        /// 获取薪酬项目列表
        /// </summary>
        public List<ConfigPublicChar> GetSalaryItems()
        {
            return _context.sqlSugarClient.Queryable<ConfigPublicChar>()
                .Where(x => x.Attribute_kind == "薪酬设置")
                .OrderBy(x => x.Pbc_id)
                .ToList();
        }
        /// <summary>
        /// 获取机构名称
        /// </summary>
        public string GetOrgName(string level, string orgId, string firstKindId, string secondKindId, string thirdKindId)
        {
            if (!short.TryParse(orgId, out short id))
            {
                return "";
            }

            switch (level?.ToLower())
            {
                case "level1":
                    var firstKind = _context.sqlSugarClient.Queryable<ConfigFileFirstKind>()
                        .First(x => x.Ffk_id == id);
                    return firstKind?.First_kind_name ?? "";

                case "level2":
                    var secondKind = _context.sqlSugarClient.Queryable<ConfigFileSecondKind>()
                        .First(x => x.Fsk_id == id);
                    return secondKind != null
                        ? secondKind.First_kind_name + " - " + secondKind.Second_kind_name
                        : "";

                case "level3":
                    var thirdKind = _context.sqlSugarClient.Queryable<ConfigFileThirdKind>()
                        .First(x => x.Ftk_id == id);
                    return thirdKind != null
                        ? thirdKind.First_kind_name + " - " + thirdKind.Second_kind_name + " - " + thirdKind.Third_kind_name
                        : "";

                default:
                    return "";
            }
        }
    }
}