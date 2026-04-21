using Application.ConfigPrimaryKeyService;
using Microsoft.AspNetCore.Mvc;

namespace WebApplication1.Controllers
{
    [ApiController]
    [Route("[controller]/[action]")]
    public class ConfigPrimaryKeyController : ControllerBase
    {
        private readonly IConfigPrimaryKeyService _service;

        public ConfigPrimaryKeyController(IConfigPrimaryKeyService service)
        {
            _service = service;
        }

        /// <summary>
        /// 查询关键字列表
        /// </summary>
        [HttpPost]
        public List<ConfigPrimaryKeyDto> GetAll()
        {
            return _service.GetAll();
        }

        /// <summary>
        /// 根据ID查询关键字
        /// </summary>
        [HttpPost]
        public ConfigPrimaryKeyDto GetById(short id)
        {
            return _service.GetById(id);
        }

        /// <summary>
        /// 添加关键字
        /// </summary>
        [HttpPut]
        public int Add(ConfigPrimaryKeyAddDto dto)
        {
            return _service.AddPrimaryKey(dto);
        }

        /// <summary>
        /// 修改关键字
        /// </summary>
        [HttpPut]
        public int Update(ConfigPrimaryKeyUpdateDto dto)
        {
            return _service.UpdatePrimaryKey(dto);
        }

        /// <summary>
        /// 删除关键字
        /// </summary>
        [HttpDelete]
        public int Delete(short id)
        {
            return _service.DeletePrimaryKey(id);
        }

        /// <summary>
        /// 获取所有数据库表名
        /// </summary>
        [HttpPost]
        public List<string> GetAllTables()
        {
            return _service.GetAllTables();
        }

        /// <summary>
        /// 根据表名获取字段列表
        /// </summary>
        [HttpPost]
        public List<TableFieldDto> GetTableFields(string tableName)
        {
            return _service.GetTableFields(tableName);
        }

        /// <summary>
        /// 批量保存关键字配置
        /// </summary>
        [HttpPut]
        public int BatchSave([FromQuery] string tableName, [FromBody] List<ConfigPrimaryKeyAddDto> list)
        {
            return _service.BatchSave(tableName, list);
        }
    }
}
