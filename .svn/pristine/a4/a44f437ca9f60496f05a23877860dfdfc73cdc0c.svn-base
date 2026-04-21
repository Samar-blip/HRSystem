using Application.ConfigFileSecondKindService;
using Application.ConfigFileThirdKindService;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;

namespace WebApplication1.Controllers
{
    [ApiController]
    [Route("[controller]/[action]")]
    public class ConfigFileThirdKindController : ControllerBase
    {
        public readonly IConfigFileThirdKindService configFileThird;
        public ConfigFileThirdKindController(IConfigFileThirdKindService configFileThird)
        {
            this.configFileThird = configFileThird;
        }

        /// <summary>
        /// III级分类查询
        /// </summary>
        [HttpPost]
        public List<ConfigFileThirdKindSelectDto> SelectThirdKind(string firstId, string secondId)
        {
            return configFileThird.SelectThirdKind(firstId, secondId);
        }

        /// <summary>
        /// 获取所有III级机构
        /// </summary>
        [HttpPost]
        public List<ConfigFileThirdKindDto> GetAll()
        {
            return configFileThird.GetAll();
        }

        /// <summary>
        /// 根据ID获取
        /// </summary>
        [HttpPost]
        public ConfigFileThirdKindDto GetById(short id)
        {
            return configFileThird.GetById(id);
        }

        /// <summary>
        /// 生成新编号（基于II级机构）
        /// </summary>
        [HttpPost]
        public string GenerateId(string firstKindId, string secondKindId)
        {
            return configFileThird.GenerateThirdKindId(firstKindId, secondKindId);
        }

        /// <summary>
        /// 添加III级机构
        /// </summary>
        [HttpPost]
        public int Add(ConfigFileThirdKindAddDto dto)
        {
            return configFileThird.AddThirdKind(dto);
        }

        /// <summary>
        /// 修改III级机构
        /// </summary>
        [HttpPost]
        public int Update(ConfigFileThirdKindUpdateDto dto)
        {
            return configFileThird.UpdateThirdKind(dto);
        }

        /// <summary>
        /// 删除III级机构
        /// </summary>
        [HttpPost]
        public int Delete(short id)
        {
            return configFileThird.DeleteThirdKind(id);
        }
    }
}