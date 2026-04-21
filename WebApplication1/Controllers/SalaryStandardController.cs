using Application.ConfigPublicCharService;
using Application.SalaryStandardService;
using Domain.Entity;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;

namespace WebApplication1.Controllers
{
    [ApiController]
    [Route("[controller]/[action]")]
    public class SalaryStandardController : ControllerBase
    {
        private readonly ISalaryStandardService _service;
        private readonly IConfigPublicCharService _configPublicCharService;

        public SalaryStandardController(ISalaryStandardService service,IConfigPublicCharService configPublicCharService)
        {
            _service = service;
            _configPublicCharService = configPublicCharService;
        }

        /// <summary>
        /// 获取下拉框列表
        /// </summary>
        [HttpPost]
        public List<SalaryStandardSelectDto> GetSelectList()
        {
            return _service.GetSelectList();
        }

        /// <summary>
        /// 分页查询
        /// </summary>
        [HttpPost]
        public FenYe<SalaryStandardDto> Select(int page, int size, string keyword = "", short? checkStatus = null)
        {
            return _service.Select(page, size, keyword, checkStatus);
        }
        /// <summary>
        /// 分页查询（带时间范围）- 用于薪酬标准查询页面
        /// </summary>
        [HttpPost]
        public FenYe<SalaryStandardDto> SelectWithTime(int page, int size, string keyword = "", short? checkStatus = null, string startTime = "", string endTime = "")
        {
            return _service.SelectWithTime(page, size, keyword, checkStatus, startTime, endTime);
        }
        /// <summary>
        /// 根据ID查询
        /// </summary>
        [HttpPost]
        public SalaryStandardDto GetById(short id)
        {
            return _service.GetById(id);
        }

        /// <summary>
        /// 生成新编号
        /// </summary>
        [HttpPost]
        public string GenerateId()
        {
            return _service.GenerateStandardId();
        }

        /// <summary>
        /// 添加
        /// </summary>
        [HttpPut]
        public int Add(SalaryStandardAddDto dto)
        {
            return _service.Add(dto);
        }

        /// <summary>
        /// 修改
        /// </summary>
        [HttpPut]
        public int Update(SalaryStandardUpdateDto dto)
        {
            return _service.Update(dto);
        }

        /// <summary>
        /// 删除
        /// </summary>
        [HttpDelete]
        public int Delete(short id)
        {
            return _service.Delete(id);
        }

        /// <summary>
        /// 复核
        /// </summary>
        [HttpPost]
        public int Check(short id, short status, string checker, string checkComment = "")
        {
            return _service.Check(id, status, checker, checkComment);
        }
        /// <summary>
        /// 薪酬标准登记（包含明细）
        /// </summary>
        [HttpPut]
        public int Register(SalaryStandardRegisterDto dto)
        {
            return _service.Register(dto);
        }

        /// <summary>
        /// 生成薪酬标准编号
        /// </summary>
        [HttpPost]
        public string GenerateId2()
        {
            return _service.GenerateStandardId();
        }
        /// <summary>
        /// 获取薪酬项目明细（根据选中的薪酬组成ID查询）
        /// </summary>
        [HttpPost]
        public List<SalaryStandardDetailsDto> GetSalaryDetails([FromBody] SalaryDetailsQueryDto queryDto)
        {
            var result = new List<SalaryStandardDetailsDto>();

            try
            {
                if (queryDto.QueryAll)
                {
                    // 查询所有薪酬项目
                    var allItems = _configPublicCharService.SelectByKind("薪酬设置");
                    result = allItems.Select(item => new SalaryStandardDetailsDto
                    {
                        Item_id = item.Pbc_id,
                        Item_name = item.Attribute_name,
                        Salary = 0
                    }).ToList();
                }
                else if (queryDto.ItemIds != null && queryDto.ItemIds.Any())
                {
                    // 根据选中的ID查询
                    var allItems = _configPublicCharService.SelectByKind("薪酬设置");
                    var selectedItems = allItems
                        .Where(item => queryDto.ItemIds.Contains(item.Pbc_id))
                        .ToList();

                    result = selectedItems.Select(item => new SalaryStandardDetailsDto
                    {
                        Item_id = item.Pbc_id,
                        Item_name = item.Attribute_name,
                        Salary = 0
                    }).ToList();
                }
            }
            catch (Exception ex)
            {
                Console.WriteLine($"查询薪酬项目明细失败: {ex.Message}");
            }

            return result;
        }
        /// <summary>
        /// 根据标准编号获取明细列表
        /// </summary>
        [HttpPost]
        public List<SalaryStandardDetailsDto> GetDetailsByStandardId(string standardId)
        {
            return _service.GetDetailsByStandardId(standardId);
        }

    }
}
