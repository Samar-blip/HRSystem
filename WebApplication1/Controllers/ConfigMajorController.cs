using Application.ConfigMajorService;
using Microsoft.AspNetCore.Mvc;

namespace WebApplication1.Controllers
{
    [ApiController]
    [Route("[controller]/[action]")]
    public class ConfigMajorController : ControllerBase
    {
        private readonly IConfigMajorService _majorService;

        public ConfigMajorController(IConfigMajorService majorService)
        {
            _majorService = majorService;
        }

        /// <summary>
        /// 职位名称分类
        /// </summary>
        /// <param name="majorKindId">职位分类ID</param>
        /// <returns></returns>
        [HttpPost]
        public List<ConfigMajorSelectDto> SelectByMajorKindId(string majorKindId)
        {
            return _majorService.SelectByMajorKindId(majorKindId);
        }
        /// <summary>
        /// 查询职位设置
        /// </summary>
        /// <returns></returns>
        [HttpPost]
        public List<ConfigMajorDto> SelectMajorKind()
        {
            return _majorService.SelectByMajorKind();
        }
        /// <summary>
        /// 删除职位设置
        /// </summary>
        /// <param name="configMajor"></param>
        /// <returns></returns>
        [HttpDelete]
        public int DeleteMajor(ConfigMajorDeleteDto configMajor)
        {
            return _majorService.DeleteMajor(configMajor);
        }
        /// <summary>
        /// 添加职位设置
        /// </summary>
        /// <param name="configMajor"></param>
        /// <returns></returns>
        [HttpPut]
        public int AddMajor(ConfigMajorAddDto configMajor)
        {
            return _majorService.AddMajor(configMajor);
        }
        [HttpPost]
        public string GenerateMajorId(string majorKindId)
        {
            return _majorService.GenerateMajorId(majorKindId);
        }
    }
}