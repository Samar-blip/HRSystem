using Domain.Entity;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Application.SalaryStandardService
{
    public interface ISalaryStandardService
    {
        // 基本CRUD
        int Add(SalaryStandardAddDto addDto);
        int Update(SalaryStandardUpdateDto updateDto);
        int Delete(short ssd_id);

        // 查询
        SalaryStandardDto GetById(short ssd_id);
        FenYe<SalaryStandardDto> Select(int page, int size, string keyword = "", short? checkStatus = null);
        FenYe<SalaryStandardDto> SelectWithTime(int page, int size, string keyword = "", short? checkStatus = null, string startTime = "", string endTime = "");

        // 下拉框
        List<SalaryStandardSelectDto> GetSelectList();

        // 复核
        int Check(short ssd_id, short status, string checker, string checkComment = "");

        // 工具方法
        string GenerateStandardId();
        // 新增：带明细的登记
        int Register(SalaryStandardRegisterDto registerDto);

        // 新增：获取薪酬标准详情（包含明细）
        SalaryStandardDetailDto GetDetailWithDetails(short ssd_id);

        // 新增：根据标准编号获取明细列表
        List<SalaryStandardDetailsDto> GetDetailsByStandardId(string standardId);
     
    }
}