// EFCore/Repositorys/SalaryGrantRepositorys.cs
using Domain.Entity;
using Domain.Repository;
using SqlCore;
using System;
using System.Collections.Generic;
using System.Linq;

namespace EFCore.Repositorys
{
    public class SalaryGrantRepositorys : ISalaryGrantRepository
    {
        private readonly SqlSugarUsersContext _context;

        public SalaryGrantRepositorys(SqlSugarUsersContext context)
        {
            _context = context;
        }

        /// <summary>
        /// 开始事务
        /// </summary>
        public void BeginTran()
        {
            _context.sqlSugarClient.Ado.BeginTran();
        }

        /// <summary>
        /// 提交事务
        /// </summary>
        public void CommitTran()
        {
            _context.sqlSugarClient.Ado.CommitTran();
        }

        /// <summary>
        /// 回滚事务
        /// </summary>
        public void RollbackTran()
        {
            _context.sqlSugarClient.Ado.RollbackTran();
        }

        /// <summary>
        /// 添加薪酬发放主表
        /// </summary>
        public int AddSalaryGrant(SalaryGrant entity)
        {
            return _context.sqlSugarClient.Insertable(entity).ExecuteCommand();
        }

        /// <summary>
        /// 添加薪酬发放明细
        /// </summary>
        public int AddSalaryGrantDetails(List<SalaryGrantDetails> details)
        {
            if (details == null || details.Count == 0) return 0;
            return _context.sqlSugarClient.Insertable(details).ExecuteCommand();
        }

        /// <summary>
        /// 生成薪酬发放编号
        /// </summary>
        public string GenerateSalaryGrantId()
        {
            string prefix = "SG";
            string timestamp = DateTime.Now.ToString("yyyyMMddHHmmssfff");
            return prefix + timestamp;
        }
    }
}