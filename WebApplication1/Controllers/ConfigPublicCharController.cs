using Application.ConfigPublicCharService;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;

namespace WebApplication1.Controllers
{
    [ApiController]
    [Route("[controller]/[action]")]
    public class ConfigPublicCharController : ControllerBase
    {
        public readonly IConfigPublicCharService _configPublicCharService;
        public ConfigPublicCharController(IConfigPublicCharService configPublicCharService)
        {
            _configPublicCharService = configPublicCharService;
        }
        /// <summary>
        /// 招聘类型查询
        /// </summary>
        /// <param name="attributeKind"></param>
        /// <returns></returns>
        [HttpPost]
        public List<ConfigPublicCharSelectDto> SelectByKind(string attributeKind)
        {
            return _configPublicCharService.SelectByKind(attributeKind);
        }
        /// <summary>
        /// 获取所有公共属性
        /// </summary>
        [HttpPost]
        public List<ConfigPublicCharDto> GetAll()
        {
            return _configPublicCharService.GetAll();
        }
        /// <summary>
        /// 删除职称
        /// </summary>
        /// <param name="attributeKindId"></param>
        /// <returns></returns>
        [HttpDelete]
        public int DeleteByKind(ConfigPublicCharDeleteTitleDto attributeKindId)
        {
            return _configPublicCharService.DeleteByKind(attributeKindId);
        }
       /// <summary>
       /// 添加公共属性
       /// </summary>
       /// <param name="dto"></param>
       /// <returns></returns>
        [HttpPut]
        public int Add(ConfigPublicCharAddDto dto)
        {
            return _configPublicCharService.AddPublicChar(dto);
        }

    }
}
