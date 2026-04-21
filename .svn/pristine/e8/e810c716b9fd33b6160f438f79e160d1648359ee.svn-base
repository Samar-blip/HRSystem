using Application.EngagemajorreleaseService;
using Domain.Entity;
using Microsoft.AspNetCore.Mvc;

namespace WebApplication1.Controllers
{
    [ApiController]
    [Route("[controller]/[action]")]
    public class EngagemajorreleaseControllers : ControllerBase
    {
        public readonly IEngagemajorreleaseService service;

        public EngagemajorreleaseControllers(IEngagemajorreleaseService service)
        {
            this.service = service;
        }

        /// <summary>
        /// 添加职位发布
        /// </summary>
        [HttpPut]
        public int Add([FromBody]EngagemajorreleaseAddDto majorRelease)
        {
            return service.Add(majorRelease);
        }

        /// <summary>
        /// 查询职位发布
        /// </summary>
        [HttpPost]
        public List<EngagemajorreleaseSelectDto> Select()
        {
            return service.Select();
        }
        /// <summary>
        /// 删除职位
        /// </summary>
        /// <param name="deleteDto"></param>
        /// <returns></returns>
        [HttpDelete]
        public int Delete(EngagemajorreleaseDeleteDto deleteDto)
        {
            return service.Delete(deleteDto);
        }
        /// <summary>
        /// 修改职位
        /// </summary>
        /// <param name="updateDto"></param>
        /// <returns></returns>
        [HttpPost]
        public int Update([FromBody] EngagemajorreleaseUpdateDto updateDto)
        {
            return service.Update(updateDto);
        }
        /// <summary>
        /// 职位修改拿ID查询
        /// </summary>
        /// <param name="id"></param>
        /// <returns></returns>
        [HttpPost]
        public List<EngagemajorreleaseSelectIdDto> SelectId(int id)
        {
            return service.Select(id);
        }
        /// <summary>
        /// 分页查询
        /// </summary>
        /// <param name="pageIndex"></param>
        /// <param name="pageSize"></param>
        /// <returns></returns>
        [HttpPost]
        public FenYe<EngagemajorreleaseSelectDto> SelectByPage(int pageIndex=1, int pageSize=3)
        {
            return service.SelectByPage(pageIndex, pageSize);
        }
    }
}