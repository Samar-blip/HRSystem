using Domain.Entity;
using Domain.Repository;
using SqlCore;

namespace EFCore.Repositorys
{
    public class ConfigMajorRepositorys : IConfigMajorRepository
    {
        private readonly SqlSugarUsersContext _context;

        public ConfigMajorRepositorys(SqlSugarUsersContext context)
        {
            _context = context;
        }

        public List<ConfigMajor> SelectByMajorKindId(string majorKindId)
        {
            return _context.sqlSugarClient.Queryable<ConfigMajor>()
                .Where(m => m.Major_kind_id == majorKindId)
                .ToList();
        }
        public List<ConfigMajor> SelectByMajorKind()
        {
            return _context.sqlSugarClient.Queryable<ConfigMajor>().ToList();
        }
        public int DeleteMajor(ConfigMajor configMajorId)
        {
            return _context.sqlSugarClient.Deleteable<ConfigMajor>().In(configMajorId.Mak_id).ExecuteCommand();
        }
        public int AddMajor(ConfigMajor configMajor)
        {
            return _context.sqlSugarClient.Insertable<ConfigMajor>(configMajor).ExecuteCommand();
        }
        public string GetMaxMajorId(string majorKindId)
        {
            return _context.sqlSugarClient.Queryable<ConfigMajor>()
                .Where(m => m.Major_kind_id == majorKindId)
                .Max(m => m.Major_id);
        }
    }
}