using Application.ConfigFileFirstKindService;
using Application.ConfigFileSecondKindService;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;

namespace WebApplication1.Controllers
{
    [ApiController]
    [Route("[controller]/[action]")]
    public class ConfigFileSecondKindController : ControllerBase
    {
        public readonly IConfigFileSecondKindService configFileSecondKind;
        public ConfigFileSecondKindController(IConfigFileSecondKindService configFileSecondKind)
        {
            this.configFileSecondKind = configFileSecondKind;
        }

        /// <summary>
        /// II级分类查询(下拉框)
        /// </summary>
        [HttpPost]
        public List<ConfigFileSecondKindSelectDto> select(string firstKindId)
        {
            return configFileSecondKind.SelectSecondKind(firstKindId);
        }

        /// <summary>
        /// 获取所有II级机构
        /// </summary>
        [HttpPost]
        public List<ConfigFileSecondKindDto> GetAll()
        {
            return configFileSecondKind.GetAll();
        }

        /// <summary>
        /// 根据ID获取
        /// </summary>
        [HttpPost]
        public ConfigFileSecondKindDto GetById(short id)
        {
            return configFileSecondKind.GetById(id);
        }

        /// <summary>
        /// 生成新编号（基于I级机构）
        /// </summary>
        [HttpPost]
        public string GenerateId(string firstKindId)
        {
            return configFileSecondKind.GenerateSecondKindId(firstKindId);
        }

        /// <summary>
        /// 添加II级机构
        /// </summary>
        [HttpPost]
        public int Add(ConfigFileSecondKindAddDto dto)
        {
            return configFileSecondKind.AddSecondKind(dto);
        }

        /// <summary>
        /// 修改II级机构
        /// </summary>
        [HttpPost]
        public int Update(ConfigFileSecondKindUpdateDto dto)
        {
            return configFileSecondKind.UpdateSecondKind(dto);
        }

        /// <summary>
        /// 删除II级机构
        /// </summary>
        [HttpPost]
        public int Delete(short id)
        {
            return configFileSecondKind.DeleteSecondKind(id);
        }
    }
}
