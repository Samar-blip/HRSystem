using Domain.Entity;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Domain.Repository
{
    public interface IConfigPrimaryKeyRepository
    {
        // 增删改查
        List<ConfigPrimaryKey> GetAll();
        ConfigPrimaryKey GetById(short prk_id);
        int Add(ConfigPrimaryKey entity);
        int Update(ConfigPrimaryKey entity);
        int Delete(short prk_id);

        // 批量操作
        int BatchAdd(List<ConfigPrimaryKey> list);
        int DeleteByTable(string tableName);

        // 检查方法
        bool IsKeyExists(string tableName, string key, short? excludeId = null);

        // 获取已配置的关键字
        List<string> GetConfiguredKeys(string tableName);
    }
}
