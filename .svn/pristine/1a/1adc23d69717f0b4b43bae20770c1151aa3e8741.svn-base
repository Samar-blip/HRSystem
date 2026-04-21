using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Application.ConfigPrimaryKeyService
{
    public interface IConfigPrimaryKeyService
    {
        List<ConfigPrimaryKeyDto> GetAll();
        ConfigPrimaryKeyDto GetById(short prk_id);
        int AddPrimaryKey(ConfigPrimaryKeyAddDto dto);
        int UpdatePrimaryKey(ConfigPrimaryKeyUpdateDto dto);
        int DeletePrimaryKey(short prk_id);

        List<string> GetAllTables();  // 获取所有表名
        List<TableFieldDto> GetTableFields(string tableName);  // 获取表字段
        int BatchSave(string tableName, List<ConfigPrimaryKeyAddDto> list);  // 批量保存
    }
}
