using Domain.Entity;
using Domain.Repository;
using SqlCore;

namespace EFCore.Repositorys
{
    public class Config_file_first_kindRepositorys : IConfig_file_first_kindResitory
    {
        private readonly SqlSugarUsersContext _context;

        public Config_file_first_kindRepositorys(SqlSugarUsersContext context)
        {
            _context = context;
        }

        /// <summary>
        /// 查询所有
        /// </summary>
        public List<ConfigFileFirstKind> select()
        {
            return _context.sqlSugarClient.Queryable<ConfigFileFirstKind>()
                .ToList();
        }

        /// <summary>
        /// 根据ID查询
        /// </summary>
        public ConfigFileFirstKind GetById(short ffk_id)
        {
            return _context.sqlSugarClient.Queryable<ConfigFileFirstKind>()
                .First(x => x.Ffk_id == ffk_id);
        }

        /// <summary>
        /// 添加
        /// </summary>
        public int Add(ConfigFileFirstKind entity)
        {
            return _context.sqlSugarClient.Insertable(entity).ExecuteCommand();
        }

        /// <summary>
        /// 更新
        /// </summary>
        public int Update(ConfigFileFirstKind entity)
        {
            return _context.sqlSugarClient.Updateable(entity).ExecuteCommand();
        }

        /// <summary>
        /// 删除
        /// </summary>
        public int Delete(short ffk_id)
        {
            return _context.sqlSugarClient.Deleteable<ConfigFileFirstKind>()
                .Where(x => x.Ffk_id == ffk_id)
                .ExecuteCommand();
        }

        /// <summary>
        /// 检查编号是否存在
        /// </summary>
        public bool IsIdExists(string first_kind_id, short? excludeId = null)
        {
            var query = _context.sqlSugarClient.Queryable<ConfigFileFirstKind>()
                .Where(x => x.First_kind_id == first_kind_id);

            if (excludeId.HasValue)
            {
                query = query.Where(x => x.Ffk_id != excludeId.Value);
            }

            return query.Any();
        }

        /// <summary>
        /// 检查名称是否存在
        /// </summary>
        public bool IsNameExists(string first_kind_name, short? excludeId = null)
        {
            var query = _context.sqlSugarClient.Queryable<ConfigFileFirstKind>()
                .Where(x => x.First_kind_name == first_kind_name);

            if (excludeId.HasValue)
            {
                query = query.Where(x => x.Ffk_id != excludeId.Value);
            }

            return query.Any();
        }

        /// <summary>
        /// 检查是否有下级机构（II级机构）
        /// </summary>
        public bool HasChildren(string first_kind_id)
        {
            return _context.sqlSugarClient.Queryable<ConfigFileSecondKind>()
                .Any(x => x.First_kind_id == first_kind_id);
        }

        /// <summary>
        /// 获取最大编号
        /// </summary>
        public string GetMaxFirstKindId()
        {
            return _context.sqlSugarClient.Queryable<ConfigFileFirstKind>()
                .Max(x => x.First_kind_id);
        }
       
    }
}
