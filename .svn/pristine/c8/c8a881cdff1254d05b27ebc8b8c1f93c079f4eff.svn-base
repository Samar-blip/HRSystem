using Domain.Entity;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Domain.Repository
{
    public interface ISalaryGrantRepository
    {
        /// <summary>
        /// 开始事务
        /// </summary>
        void BeginTran();

        /// <summary>
        /// 提交事务
        /// </summary>
        void CommitTran();

        /// <summary>
        /// 回滚事务
        /// </summary>
        void RollbackTran();

        /// <summary>
        /// 添加薪酬发放主表
        /// </summary>
        int AddSalaryGrant(SalaryGrant entity);

        /// <summary>
        /// 添加薪酬发放明细
        /// </summary>
        int AddSalaryGrantDetails(List<SalaryGrantDetails> details);

        /// <summary>
        /// 生成薪酬发放编号
        /// </summary>
        string GenerateSalaryGrantId();
    }
}
