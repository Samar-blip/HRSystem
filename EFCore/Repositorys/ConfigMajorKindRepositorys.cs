using Domain.Entity;
using Domain.Repository;
using SqlCore;

namespace EFCore.Repositorys
{
    public class ConfigMajorKindRepositorys : IConfigMajorKindRepository
    {
        private readonly SqlSugarUsersContext _context;

        public ConfigMajorKindRepositorys(SqlSugarUsersContext context)
        {
            _context = context;
        }

        public List<ConfigMajorKind> SelectAll()
        {
            return _context.sqlSugarClient.Queryable<ConfigMajorKind>()
                .ToList();
        }
        public int DeleteMajorKind(ConfigMajorKind configMajorKindId)
        {
            return _context.sqlSugarClient.Deleteable<ConfigMajorKind>().In(configMajorKindId.Mfk_id).ExecuteCommand();
        }
        public int AddMajorKind(ConfigMajorKind configMajorKind)
        {
            return _context.sqlSugarClient.Insertable(configMajorKind).ExecuteCommand();
        }
        public string GetMaxMajorKindId()
        {
            return _context.sqlSugarClient.Queryable<ConfigMajorKind>()
                .Max(m => m.Major_kind_id);
        }
    }
}