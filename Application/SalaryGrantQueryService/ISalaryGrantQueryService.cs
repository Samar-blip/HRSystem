using Domain.Entity;

namespace Application.SalaryGrantQueryService
{
    public interface ISalaryGrantQueryService
    {
        /// <summary>
        /// 获取已复核的薪酬发放列表
        /// </summary>
        FenYe<SalaryGrantQueryListDto> GetList(SalaryGrantQueryDto query);
    }
}