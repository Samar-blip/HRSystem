using Domain.Entity;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Application.SalaryPaymentMethodService
{
    public interface ISalaryPaymentMethodService
    {
        /// <summary>
        /// 获取薪酬发放方式分页数据
        /// </summary>
        FenYe<SalaryPaymentMethodResultDto> GetSalaryStatistics(SalaryPaymentMethodQueryDto query);

        /// <summary>
        /// 获取机构人员分页数据
        /// </summary>
        FenYe<OrgPersonDetailDto> GetOrgPersonList(OrgPersonQueryDto query);

        /// <summary>
        /// 获取一级机构下拉列表
        /// </summary>
        List<FirstKindSelectDto> GetFirstKindSelect();

        /// <summary>
        /// 根据一级机构获取二级机构下拉列表
        /// </summary>
        List<SecondKindSelectDto> GetSecondKindSelect(string firstKindId);

        /// <summary>
        /// 根据二级机构获取三级机构下拉列表
        /// </summary>
        List<ThirdKindSelectDto> GetThirdKindSelect(string secondKindId);
        /// <summary>
        /// 获取薪酬发放登记详情
        /// </summary>
        SalaryRegisterDetailDto GetSalaryDetail(SalaryRegisterQueryDto query);

        /// <summary>
        /// 提交薪酬发放登记
        /// </summary>
        bool SubmitRegister(SalaryRegisterSubmitDto submitDto);
        /// <summary>
        /// 获取人员详情
        /// </summary>
        OrgPersonDetailDto GetOrgPersonDetail(string humanId);
        /// <summary>
        /// 获取薪酬项目列表
        /// </summary>
        List<SalaryItemDto> GetSalaryItems();


    }

    /// <summary>
    /// 一级机构下拉DTO
    /// </summary>
    public class FirstKindSelectDto
    {
        public string First_kind_id { get; set; }
        public string First_kind_name { get; set; }
    }

    /// <summary>
    /// 二级机构下拉DTO
    /// </summary>
    public class SecondKindSelectDto
    {
        public string Second_kind_id { get; set; }
        public string Second_kind_name { get; set; }
    }

    /// <summary>
    /// 三级机构下拉DTO
    /// </summary>
    public class ThirdKindSelectDto
    {
        public string Third_kind_id { get; set; }
        public string Third_kind_name { get; set; }
    }
}
