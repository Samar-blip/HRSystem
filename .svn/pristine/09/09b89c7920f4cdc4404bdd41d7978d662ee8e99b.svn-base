using Domain.Entity;
using Domain.Repository;
using SqlCore;
using System;
using System.Collections.Generic;
using System.Linq;

namespace EFCore.Repositorys
{
    public class SalaryGrantReviewRepositorys : ISalaryGrantReviewRepository
    {
        private readonly SqlSugarUsersContext _context;

        public SalaryGrantReviewRepositorys(SqlSugarUsersContext context)
        {
            _context = context;
        }

        /// <summary>
        /// 获取薪酬发放列表
        /// </summary>
        public List<SalaryGrant> GetSalaryGrantList(string salaryGrantId, string orgName, short? checkStatus,
            int page, int size, out int total)
        {
            var query = _context.sqlSugarClient.Queryable<SalaryGrant>();

            if (!string.IsNullOrEmpty(salaryGrantId))
            {
                query = query.Where(x => x.Salary_grant_id.Contains(salaryGrantId));
            }

            if (!string.IsNullOrEmpty(orgName))
            {
                query = query.Where(x =>
                    x.First_kind_name.Contains(orgName) ||
                    x.Second_kind_name.Contains(orgName) ||
                    x.Third_kind_name.Contains(orgName));
            }

            if (checkStatus.HasValue)
            {
                query = query.Where(x => x.Check_status == checkStatus.Value);
            }

            total = query.Count();

            return query
                .OrderByDescending(x => x.Regist_time)
                .Skip((page - 1) * size)
                .Take(size)
                .ToList();
        }

        /// <summary>
        /// 根据ID获取薪酬发放信息
        /// </summary>
        public SalaryGrant GetSalaryGrantById(int sgrId)
        {
            return _context.sqlSugarClient.Queryable<SalaryGrant>()
                .First(x => x.Sgr_id == sgrId);
        }

        /// <summary>
        /// 根据薪酬发放编号获取明细列表
        /// </summary>
        public List<SalaryGrantDetails> GetSalaryGrantDetails(string salaryGrantId)
        {
            return _context.sqlSugarClient.Queryable<SalaryGrantDetails>()
                .Where(x => x.Salary_grant_id == salaryGrantId)
                .OrderBy(x => x.Grd_id)
                .ToList();
        }

        /// <summary>
        /// 复核薪酬发放
        /// </summary>
        public bool CheckSalaryGrant(int sgrId, short status, string checker, string checkComment)
        {
            var entity = _context.sqlSugarClient.Queryable<SalaryGrant>()
                .First(x => x.Sgr_id == sgrId);

            if (entity == null) return false;

            // 如果复核不通过，需要回退已发放的薪酬
            if (status == 2)
            {
                var details = GetSalaryGrantDetails(entity.Salary_grant_id);
                foreach (var detail in details)
                {
                    var humanFile = _context.sqlSugarClient.Queryable<HumanFile>()
                        .First(x => x.Human_id == detail.Human_id);

                    if (humanFile != null)
                    {
                        humanFile.Paid_salary_sum = (humanFile.Paid_salary_sum ?? 0) - (detail.Salary_paid_sum ?? 0);
                        _context.sqlSugarClient.Updateable(humanFile)
                            .UpdateColumns(x => new { x.Paid_salary_sum })
                            .ExecuteCommand();
                    }
                }
            }

            entity.Check_status = status;
            entity.Checker = checker;
            entity.Check_time = DateTime.Now;

            var result = _context.sqlSugarClient.Updateable(entity)
                .UpdateColumns(x => new { x.Check_status, x.Checker, x.Check_time })
                .ExecuteCommand();

            return result > 0;
        }

        /// <summary>
        /// 检查当月是否已发放薪酬（已复核）
        /// </summary>
        public bool IsMonthPaid(string firstKindId, string secondKindId, string thirdKindId, string yearMonth)
        {
            var query = _context.sqlSugarClient.Queryable<SalaryGrant>()
                .Where(x => x.First_kind_id == firstKindId)
                .Where(x => x.Check_status == 1);

            if (!string.IsNullOrEmpty(secondKindId))
            {
                query = query.Where(x => x.Second_kind_id == secondKindId);
            }

            if (!string.IsNullOrEmpty(thirdKindId))
            {
                query = query.Where(x => x.Third_kind_id == thirdKindId);
            }

            if (DateTime.TryParse(yearMonth + "-01", out DateTime startDate))
            {
                var endDate = startDate.AddMonths(1);
                query = query.Where(x => x.Regist_time >= startDate && x.Regist_time < endDate);
            }

            return query.Any();
        }

        /// <summary>
        /// 检查当月是否有待复核记录
        /// </summary>
        public bool HasPendingRecord(string firstKindId, string secondKindId, string thirdKindId, string yearMonth)
        {
            var query = _context.sqlSugarClient.Queryable<SalaryGrant>()
                .Where(x => x.First_kind_id == firstKindId)
                .Where(x => x.Check_status == 0);  // 待复核

            if (!string.IsNullOrEmpty(secondKindId))
            {
                query = query.Where(x => x.Second_kind_id == secondKindId);
            }

            if (!string.IsNullOrEmpty(thirdKindId))
            {
                query = query.Where(x => x.Third_kind_id == thirdKindId);
            }

            if (DateTime.TryParse(yearMonth + "-01", out DateTime startDate))
            {
                var endDate = startDate.AddMonths(1);
                query = query.Where(x => x.Regist_time >= startDate && x.Regist_time < endDate);
            }

            return query.Any();
        }

        /// <summary>
        /// 检查当月是否已发放薪酬（已复核），排除指定记录
        /// </summary>
        public bool IsMonthPaidExclude(string firstKindId, string secondKindId, string thirdKindId, string yearMonth, int? excludeSgrId)
        {
            var query = _context.sqlSugarClient.Queryable<SalaryGrant>()
                .Where(x => x.First_kind_id == firstKindId)
                .Where(x => x.Check_status == 1);

            if (!string.IsNullOrEmpty(secondKindId))
            {
                query = query.Where(x => x.Second_kind_id == secondKindId);
            }

            if (!string.IsNullOrEmpty(thirdKindId))
            {
                query = query.Where(x => x.Third_kind_id == thirdKindId);
            }

            if (excludeSgrId.HasValue)
            {
                query = query.Where(x => x.Sgr_id != excludeSgrId.Value);
            }

            if (DateTime.TryParse(yearMonth + "-01", out DateTime startDate))
            {
                var endDate = startDate.AddMonths(1);
                query = query.Where(x => x.Regist_time >= startDate && x.Regist_time < endDate);
            }

            return query.Any();
        }
    }
}