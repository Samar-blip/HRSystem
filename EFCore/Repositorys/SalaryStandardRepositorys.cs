using Domain.Entity;
using Domain.Repository;
using SqlCore;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace EFCore.Repositorys
{
    public class SalaryStandardRepositorys : ISalaryStandardRepository
    {
        private readonly SqlSugarUsersContext _context;

        public SalaryStandardRepositorys(SqlSugarUsersContext context)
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
        /// 添加
        /// </summary>
        public int Add(SalaryStandard entity)
        {
            return _context.sqlSugarClient.Insertable(entity).ExecuteCommand();
        }

        /// <summary>
        /// 更新
        /// </summary>
        public int Update(SalaryStandard entity)
        {
            return _context.sqlSugarClient.Updateable(entity).ExecuteCommand();
        }

        /// <summary>
        /// 删除
        /// </summary>
        public int Delete(short ssd_id)
        {
            return _context.sqlSugarClient.Deleteable<SalaryStandard>()
                .Where(x => x.Ssd_id == ssd_id)
                .ExecuteCommand();
        }

        /// <summary>
        /// 根据ID查询
        /// </summary>
        public SalaryStandard GetById(short ssd_id)
        {
            return _context.sqlSugarClient.Queryable<SalaryStandard>()
                .First(x => x.Ssd_id == ssd_id);
        }

        /// <summary>
        /// 根据标准编号查询
        /// </summary>
        public SalaryStandard GetByStandardId(string standardId)
        {
            return _context.sqlSugarClient.Queryable<SalaryStandard>()
                .First(x => x.Standard_id == standardId);
        }

        /// <summary>
        /// 获取列表（分页用）
        /// </summary>
        public List<SalaryStandard> GetList(string keyword = "", short? checkStatus = null)
        {
            var query = _context.sqlSugarClient.Queryable<SalaryStandard>();

            if (!string.IsNullOrEmpty(keyword))
            {
                query = query.Where(x =>
                    x.Standard_id.Contains(keyword) ||
                    x.Standard_name.Contains(keyword) ||
                    x.Designer.Contains(keyword));
            }

            if (checkStatus.HasValue)
            {
                query = query.Where(x => x.Check_status == checkStatus.Value);
            }

            return query.OrderByDescending(x => x.Regist_time).ToList();
        }

        /// <summary>
        /// 获取总数
        /// </summary>
        public int GetTotalCount(string keyword = "", short? checkStatus = null)
        {
            var query = _context.sqlSugarClient.Queryable<SalaryStandard>();

            if (!string.IsNullOrEmpty(keyword))
            {
                query = query.Where(x =>
                    x.Standard_id.Contains(keyword) ||
                    x.Standard_name.Contains(keyword) ||
                    x.Designer.Contains(keyword));
            }

            if (checkStatus.HasValue)
            {
                query = query.Where(x => x.Check_status == checkStatus.Value);
            }

            return query.Count();
        }
        /// <summary>
        /// 获取列表（带时间范围）
        /// </summary>
        public List<SalaryStandard> GetListWithTime(string keyword = "", short? checkStatus = null, string startTime = "", string endTime = "")
        {
            var query = _context.sqlSugarClient.Queryable<SalaryStandard>();

            // 关键字模糊查询
            if (!string.IsNullOrEmpty(keyword))
            {
                query = query.Where(x =>
                    x.Standard_id.Contains(keyword) ||
                    x.Standard_name.Contains(keyword) ||
                    x.Designer.Contains(keyword));
            }

            // 复核状态筛选
            if (checkStatus.HasValue)
            {
                query = query.Where(x => x.Check_status == checkStatus.Value);
            }

            // 时间范围查询：大于等于起始日期，小于等于结束日期
            if (!string.IsNullOrEmpty(startTime))
            {
                var startDateTime = DateTime.Parse(startTime).Date;
                query = query.Where(x => x.Regist_time >= startDateTime);
            }

            if (!string.IsNullOrEmpty(endTime))
            {
                var endDateTime = DateTime.Parse(endTime).Date.AddDays(1).AddSeconds(-1);
                query = query.Where(x => x.Regist_time <= endDateTime);
            }

            return query.OrderByDescending(x => x.Regist_time).ToList();
        }

        /// <summary>
        /// 获取总数（带时间范围）
        /// </summary>
        public int GetTotalCountWithTime(string keyword = "", short? checkStatus = null, string startTime = "", string endTime = "")
        {
            var query = _context.sqlSugarClient.Queryable<SalaryStandard>();

            // 关键字模糊查询
            if (!string.IsNullOrEmpty(keyword))
            {
                query = query.Where(x =>
                    x.Standard_id.Contains(keyword) ||
                    x.Standard_name.Contains(keyword) ||
                    x.Designer.Contains(keyword));
            }

            // 复核状态筛选
            if (checkStatus.HasValue)
            {
                query = query.Where(x => x.Check_status == checkStatus.Value);
            }

            // 时间范围查询
            if (!string.IsNullOrEmpty(startTime))
            {
                var startDateTime = DateTime.Parse(startTime).Date;
                query = query.Where(x => x.Regist_time >= startDateTime);
            }

            if (!string.IsNullOrEmpty(endTime))
            {
                var endDateTime = DateTime.Parse(endTime).Date.AddDays(1).AddSeconds(-1);
                query = query.Where(x => x.Regist_time <= endDateTime);
            }

            return query.Count();
        }
        /// <summary>
        /// 获取下拉框列表
        /// </summary>
        public List<SalaryStandard> GetSelectList()
        {
            return _context.sqlSugarClient.Queryable<SalaryStandard>()
                .Where(x => x.Check_status == 1)
                .OrderBy(x => x.Standard_id)
                .ToList();
        }

        /// <summary>
        /// 复核
        /// </summary>
        public int Check(short ssd_id, short status, string checker, string checkComment = "")
        {
            var entity = GetById(ssd_id);
            if (entity == null) return 0;

            entity.Check_status = status;
            entity.Checker = checker;
            entity.Check_time = DateTime.Now;
            entity.Check_comment = checkComment;

            return _context.sqlSugarClient.Updateable(entity)
                .UpdateColumns(x => new { x.Check_status, x.Checker, x.Check_time, x.Check_comment })
                .ExecuteCommand();
        }

        /// <summary>
        /// 检查标准编号是否存在
        /// </summary>
        public bool IsStandardIdExists(string standardId, short? excludeId = null)
        {
            var query = _context.sqlSugarClient.Queryable<SalaryStandard>()
                .Where(x => x.Standard_id == standardId);

            if (excludeId.HasValue)
            {
                query = query.Where(x => x.Ssd_id != excludeId.Value);
            }

            return query.Any();
        }

        /// <summary>
        /// 检查标准名称是否存在
        /// </summary>
        public bool IsStandardNameExists(string standardName, short? excludeId = null)
        {
            var query = _context.sqlSugarClient.Queryable<SalaryStandard>()
                .Where(x => x.Standard_name == standardName);

            if (excludeId.HasValue)
            {
                query = query.Where(x => x.Ssd_id != excludeId.Value);
            }

            return query.Any();
        }

        /// <summary>
        /// 生成标准编号（格式：SS + 3位序号）
        /// </summary>
        public string GenerateStandardId()
        {
            var maxId = _context.sqlSugarClient.Queryable<SalaryStandard>()
                .Where(x => x.Standard_id != null && x.Standard_id.StartsWith("SS"))
                .Select(x => x.Standard_id)
                .ToList()
                .Select(x => int.TryParse(x?.Substring(2), out int num) ? num : 0)
                .DefaultIfEmpty(0)
                .Max();

            var seq = (maxId + 1).ToString().PadLeft(3, '0');
            return $"SS{seq}";
        }

        /// <summary>
        /// 添加薪酬项目明细
        /// </summary>
        public int AddDetails(List<SalaryStandardDetails> details)
        {
            if (details == null || details.Count == 0) return 0;
            return _context.sqlSugarClient.Insertable(details).ExecuteCommand();
        }

        /// <summary>
        /// 根据标准编号查询明细
        /// </summary>
        public List<SalaryStandardDetails> GetDetailsByStandardId(string standardId)
        {
            return _context.sqlSugarClient.Queryable<SalaryStandardDetails>()
                .Where(x => x.Standard_id == standardId)
                .OrderBy(x => x.Item_id)
                .ToList();
        }

        /// <summary>
        /// 根据标准编号删除明细
        /// </summary>
        public int DeleteDetailsByStandardId(string standardId)
        {
            return _context.sqlSugarClient.Deleteable<SalaryStandardDetails>()
                .Where(x => x.Standard_id == standardId)
                .ExecuteCommand();
        }
    }
}