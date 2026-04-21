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
    public class ConfigFileSecondKindRepositorys : IConfigFileSecondKindRepository
    {
        private readonly SqlSugarUsersContext _context;

        public ConfigFileSecondKindRepositorys(SqlSugarUsersContext sqlSugarUsersContext)
        {
            this._context = sqlSugarUsersContext;
        }

        /// <summary>
        /// 根据I级机构ID查询II级机构（下拉框用）
        /// </summary>
        public List<ConfigFileSecondKind> SelectII(string firstKindId)
        {
            return _context.sqlSugarClient.Queryable<ConfigFileSecondKind>()
                .Where(x => x.First_kind_id == firstKindId)
                .ToList();
        }

        /// <summary>
        /// 查询所有II级机构
        /// </summary>
        public List<ConfigFileSecondKind> GetAll()
        {
            return _context.sqlSugarClient.Queryable<ConfigFileSecondKind>()
                .ToList();
        }

        /// <summary>
        /// 根据ID查询
        /// </summary>
        public ConfigFileSecondKind GetById(short fsk_id)
        {
            return _context.sqlSugarClient.Queryable<ConfigFileSecondKind>()
                .First(x => x.Fsk_id == fsk_id);
        }

        /// <summary>
        /// 添加
        /// </summary>
        public int Add(ConfigFileSecondKind entity)
        {
            return _context.sqlSugarClient.Insertable(entity).ExecuteCommand();
        }

        /// <summary>
        /// 修改
        /// </summary>
        public int Update(ConfigFileSecondKind entity)
        {
            return _context.sqlSugarClient.Updateable(entity).ExecuteCommand();
        }

        /// <summary>
        /// 删除
        /// </summary>
        public int Delete(short fsk_id)
        {
            return _context.sqlSugarClient.Deleteable<ConfigFileSecondKind>()
                .Where(x => x.Fsk_id == fsk_id)
                .ExecuteCommand();
        }

        /// <summary>
        /// 检查编号是否存在
        /// </summary>
        public bool IsIdExists(string secondKindId, short? excludeId = null)
        {
            var query = _context.sqlSugarClient.Queryable<ConfigFileSecondKind>()
                .Where(x => x.Second_kind_id == secondKindId);

            if (excludeId.HasValue)
            {
                query = query.Where(x => x.Fsk_id != excludeId.Value);
            }

            return query.Any();
        }

        /// <summary>
        /// 检查名称是否存在
        /// </summary>
        public bool IsNameExists(string secondKindName, short? excludeId = null)
        {
            var query = _context.sqlSugarClient.Queryable<ConfigFileSecondKind>()
                .Where(x => x.Second_kind_name == secondKindName);

            if (excludeId.HasValue)
            {
                query = query.Where(x => x.Fsk_id != excludeId.Value);
            }

            return query.Any();
        }

        /// <summary>
        /// 检查是否有下级机构（III级机构）
        /// </summary>
        public bool HasChildren(string secondKindId)
        {
            return _context.sqlSugarClient.Queryable<ConfigFileThirdKind>()
                .Any(x => x.Second_kind_id == secondKindId);
        }

        /// <summary>
        /// 获取最大编号
        /// </summary>
        public string GetMaxSecondKindId()
        {
            return _context.sqlSugarClient.Queryable<ConfigFileSecondKind>()
                .Max(x => x.Second_kind_id);
        }

        public bool IsIdExistsInFirstKind(string firstKindId, string secondKindId, short? excludeId = null)
        {
            throw new NotImplementedException();
        }

        public bool IsIdExists(string secondKindId, int? excludeId = null)
        {
            throw new NotImplementedException();
        }

        public bool IsNameExistsInFirstKind(string firstKindId, string secondKindName, short? excludeId = null)
        {
            throw new NotImplementedException();
        }

        public string GetMaxSecondKindIdByFirstKind(string firstKindId)
        {
            throw new NotImplementedException();
        }
    }
}
