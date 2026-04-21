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
    public class ConfigPublicCharRepositorys : IConfigPublicCharRepository
    {
        private readonly SqlSugarUsersContext _context;

        public ConfigPublicCharRepositorys(SqlSugarUsersContext context)
        {
            _context = context;
        }

        public List<ConfigPublicChar> SelectByKind(string attributeKind)
        {
            return _context.sqlSugarClient.Queryable<ConfigPublicChar>()
                .Where(c => c.Attribute_kind == attributeKind)
                .ToList();
        }
        public int TitleByKind(ConfigPublicChar attributeKindId)
        {
            int result = _context.sqlSugarClient.Deleteable<ConfigPublicChar>().In(attributeKindId.Pbc_id).ExecuteCommand();
            return result;
        }
        public int Add(ConfigPublicChar entity)
        {
            return _context.sqlSugarClient.Insertable(entity).ExecuteCommand();
        }

        public bool IsNameExists(string attributeKind, string attributeName)
        {
            return _context.sqlSugarClient.Queryable<ConfigPublicChar>()
                .Any(c => c.Attribute_kind == attributeKind && c.Attribute_name == attributeName);
        }
        public List<ConfigPublicChar> GetAll()
        {
            return _context.sqlSugarClient.Queryable<ConfigPublicChar>()
                .ToList();
        }
    }
}
