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
    public class ConfigFileThirdKindRepositorys : IConfigFilethirdKindRepository
    {
        private readonly SqlSugarUsersContext _context;

        public ConfigFileThirdKindRepositorys(SqlSugarUsersContext sqlSugarUsersContext)
        {
            this._context = sqlSugarUsersContext;
        }

        public List<ConfigFileThirdKind> SelectIII(string firstId, string secondId)
        {
            return _context.sqlSugarClient.Queryable<ConfigFileThirdKind>()
                .Where(s => s.First_kind_id == firstId
                    && s.Second_kind_id == secondId
                    && s.Second_kind_id != null
                    && s.Second_kind_name != null)
                .ToList();
        }

        public List<ConfigFileThirdKind> GetAll()
        {
            return _context.sqlSugarClient.Queryable<ConfigFileThirdKind>()
                .ToList();
        }

        public ConfigFileThirdKind GetById(short ftk_id)
        {
            return _context.sqlSugarClient.Queryable<ConfigFileThirdKind>()
                .First(t => t.Ftk_id == ftk_id);
        }

        public int Add(ConfigFileThirdKind entity)
        {
            return _context.sqlSugarClient.Insertable(entity).ExecuteCommand();
        }

        public int Update(ConfigFileThirdKind entity)
        {
            return _context.sqlSugarClient.Updateable(entity).ExecuteCommand();
        }

        public int Delete(short ftk_id)
        {
            return _context.sqlSugarClient.Deleteable<ConfigFileThirdKind>()
                .Where(t => t.Ftk_id == ftk_id)
                .ExecuteCommand();
        }

        /// <summary>
        /// 检查同一II级机构下编号是否存在
        /// </summary>
        public bool IsIdExistsInSecondKind(string firstKindId, string secondKindId, string thirdKindId, short? excludeId = null)
        {
            var query = _context.sqlSugarClient.Queryable<ConfigFileThirdKind>()
                .Where(x => x.First_kind_id == firstKindId
                    && x.Second_kind_id == secondKindId
                    && x.Third_kind_id == thirdKindId);

            if (excludeId.HasValue)
            {
                query = query.Where(x => x.Ftk_id != excludeId.Value);
            }

            return query.Any();
        }

        /// <summary>
        /// 检查同一II级机构下名称是否存在
        /// </summary>
        public bool IsNameExistsInSecondKind(string firstKindId, string secondKindId, string thirdKindName, short? excludeId = null)
        {
            var query = _context.sqlSugarClient.Queryable<ConfigFileThirdKind>()
                .Where(x => x.First_kind_id == firstKindId
                    && x.Second_kind_id == secondKindId
                    && x.Third_kind_name == thirdKindName);

            if (excludeId.HasValue)
            {
                query = query.Where(x => x.Ftk_id != excludeId.Value);
            }

            return query.Any();
        }

        /// <summary>
        /// 获取指定II级机构下的最大编号
        /// </summary>
        public string GetMaxThirdKindIdBySecondKind(string firstKindId, string secondKindId)
        {
            return _context.sqlSugarClient.Queryable<ConfigFileThirdKind>()
                .Where(x => x.First_kind_id == firstKindId && x.Second_kind_id == secondKindId)
                .Max(x => x.Third_kind_id);
        }
    }
}