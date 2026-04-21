using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using Application.ConfigFileFirstKindService;
namespace WebApplication1.Controllers
{
    [ApiController]
    [Route("[controller]/[action]")]
    public class ConfigFileFirstKindController : ControllerBase
    {
        public readonly IConfigFileFirstKindService configFileFirstKind;
        public ConfigFileFirstKindController(IConfigFileFirstKindService configFileFirstKind)
        {
            this.configFileFirstKind = configFileFirstKind;
        }
        /// <summary>
        /// I级分类查询（下拉框）
        /// </summary>
        [HttpPost]
        public List<ConfigFileFirstKindSelectDto> select()
        {
            return configFileFirstKind.select();
        }

        /// <summary>
        /// 获取所有I级机构（列表）
        /// </summary>
        [HttpPost]
        public List<ConfigFileFirstKindDto> GetAll()
        {
            return configFileFirstKind.GetAll();
        }

        /// <summary>
        /// 根据ID获取
        /// </summary>
        [HttpPost]
        public ConfigFileFirstKindDto GetById(short id)
        {
            return configFileFirstKind.GetById(id);
        }

        /// <summary>
        /// 生成新编号
        /// </summary>
        [HttpPost]
        public string GenerateId()
        {
            return configFileFirstKind.GenerateFirstKindId();
        }

        /// <summary>
        /// 添加I级机构
        /// </summary>
        [HttpPost]
        public int Add(ConfigFileFirstKindAddDto dto)
        {
            return configFileFirstKind.AddFirstkingd(dto);
        }

        /// <summary>
        /// 修改I级机构
        /// </summary>
        [HttpPost]
        public int Update(ConfigFileFirstKindUpdateDto dto)
        {
            return configFileFirstKind.UpdateFirstkingd(dto);
        }

        /// <summary>
        /// 删除I级机构
        /// </summary>
        [HttpPost]
        public int Delete(short id)
        {
            return configFileFirstKind.DeleteFirstkingd(id);
        }
    }
}
