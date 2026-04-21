using Application.HumanFileService;
using Domain.Entity;
using Microsoft.AspNetCore.Mvc;

namespace WebApplication1.Controllers
{
    [ApiController]
    [Route("[controller]/[action]")]
    public class HumanFileController : ControllerBase
    {
        private readonly IHumanFileService _service;

        public HumanFileController(IHumanFileService service)
        {
            _service = service;
        }

        /// <summary>
        /// 添加人力资源档案
        /// </summary>
        [HttpPut]
        public int Add(HumanFileAddDto dto)
        {
            return _service.Add(dto);
        }

        /// <summary>
        /// 修改人力资源档案
        /// </summary>
        [HttpPut]
        public int Update(HumanFileUpdateDto dto)
        {
            return _service.Update(dto);
        }

        /// <summary>
        /// 分页查询人力资源档案
        /// </summary>
        [HttpPost]
        public FenYe<HumanFileSelectDto> Select(int page, int size, string keyword = "", short? checkStatus = null)
        {
            return _service.Select(page, size, keyword, checkStatus);
        }
        /// <summary>
        /// 查询已删除的人力资源档案（用于恢复）
        /// </summary>
        [HttpPost]
        public FenYe<HumanFileSelectDto> SelectDeleted(int page, int size, string keyword = "")
        {
            return _service.SelectDeleted(page, size, keyword);
        }
        /// <summary>
        /// 根据ID查询
        /// </summary>
        [HttpPost]
        public HumanFileSelectDto GetById(short id)
        {
            return _service.GetById(id);
        }
        /// <summary>
        /// 根据ID查询完整档案详情（用于复核页面）
        /// </summary>
        [HttpPost]
        public HumanFileDetailDto GetDetailById(short id)
        {
            return _service.GetDetailById(id);
        }
        /// <summary>
        /// 复核档案
        /// </summary>
        [HttpPut]
        public int Check(short id, short status, string checker, string checkComment = "")
        {
            return _service.Check(id, status, checker, checkComment);
        }

        /// <summary>
        /// 逻辑删除
        /// </summary>
        [HttpDelete]
        public int Delete(short id, string deleter)
        {
            return _service.Delete(id, deleter);
        }

        /// <summary>
        /// 恢复档案
        /// </summary>
        [HttpPut]
        public int Recover(short id, string recoverer)
        {
            return _service.Recover(id, recoverer);
        }

        /// <summary>
        /// 永久删除
        /// </summary>
        [HttpDelete]
        public int DeletePermanently(short id)
        {
            return _service.DeletePermanently(id);
        }

        /// <summary>
        /// 获取档案操作历史
        /// </summary>
        [HttpPost]
        public FenYe<HumanFileDigSelectDto> GetHistory(int page, int size, string humanId)
        {
            return _service.GetHistory(page, size, humanId);
        }
        /// <summary>
        /// 查询可以调动信息
        /// </summary>
        /// <param name="query"></param>
        /// <param name="pageSize"></param>
        /// <param name="pageNum"></param>
        /// <returns></returns>
        [HttpPost]
        public FenYe<HumanFileSelectDto> SelectInfo(
           string? first_kind_name,
           string? second_kind_name,
           string? third_kind_name,
           DateTime? startDate,
           DateTime? endDate,
           int pageSize,
           int pageNum)
        {
            ModelState.Clear();  // 清除自动验证
            return _service.SelectInfo(first_kind_name,
                    second_kind_name,
                    third_kind_name,
                    startDate,
                    endDate,
                    pageSize,
                    pageNum);
        }
    }
}
