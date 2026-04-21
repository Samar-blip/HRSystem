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
    public class ConfigPrimaryKeyRepositorys : IConfigPrimaryKeyRepository
    {
        private readonly SqlSugarUsersContext _context;

        public ConfigPrimaryKeyRepositorys(SqlSugarUsersContext context)
        {
            _context = context;
        }

        public List<ConfigPrimaryKey> GetAll()
        {
            return _context.sqlSugarClient.Queryable<ConfigPrimaryKey>() 
                .ToList();
        }

        public ConfigPrimaryKey GetById(short prk_id)
        {
            return _context.sqlSugarClient.Queryable<ConfigPrimaryKey>()
                .First(x => x.Prk_id == prk_id);
        }

        public int Add(ConfigPrimaryKey entity)
        {
            return _context.sqlSugarClient.Insertable(entity).ExecuteCommand();
        }

        public int Update(ConfigPrimaryKey entity)
        {
            return _context.sqlSugarClient.Updateable(entity).ExecuteCommand();
        }

        public int Delete(short prk_id)
        {
            return _context.sqlSugarClient.Deleteable<ConfigPrimaryKey>()
                .Where(x => x.Prk_id == prk_id)
                .ExecuteCommand();
        }

        public int BatchAdd(List<ConfigPrimaryKey> list)
        {
            return _context.sqlSugarClient.Insertable(list).ExecuteCommand();
        }

        public int DeleteByTable(string tableName)
        {
            return _context.sqlSugarClient.Deleteable<ConfigPrimaryKey>()
                .Where(x => x.Primary_key_table == tableName)
                .ExecuteCommand();
        }

        public bool IsKeyExists(string tableName, string key, short? excludeId = null)
        {
            var query = _context.sqlSugarClient.Queryable<ConfigPrimaryKey>()
                .Where(x => x.Primary_key_table == tableName && x.Primary_key == key);

            if (excludeId.HasValue)
            {
                query = query.Where(x => x.Prk_id != excludeId.Value);
            }

            return query.Any();
        }

        public List<string> GetConfiguredKeys(string tableName)
        {
            return _context.sqlSugarClient.Queryable<ConfigPrimaryKey>()
                .Where(x => x.Primary_key_table == tableName && x.Primary_key_status == true)
                .Select(x => x.Primary_key)
                .ToList();
        }
    }
}
