// EFCore/Repositorys/SalaryGrantQueryRepositorys.cs
using Domain.Entity;
using Domain.Repository;
using SqlCore;
using System;
using System.Collections.Generic;
using System.Linq;

namespace EFCore.Repositorys
{
    public class SalaryGrantQueryRepositorys : ISalaryGrantQueryRepository
    {
        private readonly SqlSugarUsersContext _context;

        public SalaryGrantQueryRepositorys(SqlSugarUsersContext context)
        {
            _context = context;
        }

        /// <summary>
        /// 获取已复核的薪酬发放列表
        /// </summary>
        public List<SalaryGrant> GetCheckedSalaryGrantList(
            string salaryGrantId,
            string keyword,
            string startTime,
            string endTime,
            int page,
            int size,
            out int total)
        {
            var query = _context.sqlSugarClient.Queryable<SalaryGrant>()
                .Where(x => x.Check_status == 1);  // 只查询已复核的数据

            // 薪酬单号模糊查询
            if (!string.IsNullOrEmpty(salaryGrantId))
            {
                query = query.Where(x => x.Salary_grant_id.Contains(salaryGrantId));
            }

            // 关键字模糊查询（机构名称或登记人）
            if (!string.IsNullOrEmpty(keyword))
            {
                query = query.Where(x =>
                    x.First_kind_name.Contains(keyword) ||
                    x.Second_kind_name.Contains(keyword) ||
                    x.Third_kind_name.Contains(keyword) ||
                    x.Register.Contains(keyword));
            }

            // 开始时间
            if (!string.IsNullOrEmpty(startTime) && DateTime.TryParse(startTime, out DateTime startDate))
            {
                query = query.Where(x => x.Regist_time >= startDate);
            }

            // 结束时间
            if (!string.IsNullOrEmpty(endTime) && DateTime.TryParse(endTime, out DateTime endDate))
            {
                var endDateTime = endDate.Date.AddDays(1).AddSeconds(-1);
                query = query.Where(x => x.Regist_time <= endDateTime);
            }

            total = query.Count();

            return query
                .OrderByDescending(x => x.Regist_time)
                .Skip((page - 1) * size)
                .Take(size)
                .ToList();
        }
    }
}