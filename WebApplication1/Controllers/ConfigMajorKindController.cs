using Application.ConfigMajorKindService;
using Microsoft.AspNetCore.Mvc;

namespace WebApplication1.Controllers
{
    [ApiController]
    [Route("[controller]/[action]")]
    public class ConfigMajorKindController : ControllerBase
    {
        private readonly IConfigMajorKindService _majorKindService;

        public ConfigMajorKindController(IConfigMajorKindService majorKindService)
        {
            _majorKindService = majorKindService;
        }

        /// <summary>
        /// 职位分类下拉框
        /// </summary>
        /// <returns></returns>
        [HttpPost]
        public List<ConfigMajorKindSelectDto> SelectAll()
        {
            return _majorKindService.SelectAll();
        }
        /// <summary>
        /// 删除职位分类
        /// </summary>
        /// <param name="configMajorKindId"></param>
        /// <returns></returns>
        [HttpDelete]
        public int DeleteMajorKind(ConfigMajorKindDeleteDto configMajorKindId)
        {
            return _majorKindService.DeleteMajorKind(configMajorKindId);
        }
        /// <summary>
        /// 添加职位分类
        /// </summary>
        /// <param name="configMajorKind"></param>
        /// <returns></returns>
        [HttpPut]
        public int AddMajorKind(ConfigMajorKindAddDto configMajorKind)
        {
            return _majorKindService.AddMajorKind(configMajorKind);
        }
        /// <summary>
        /// 生成新编号
        /// </summary>
        [HttpPost]
        public string GenerateId()
        {
            return _majorKindService.GenerateMajorKindId();
        }

    }
}