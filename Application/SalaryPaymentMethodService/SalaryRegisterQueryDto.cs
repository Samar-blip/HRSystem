using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Application.SalaryPaymentMethodService
{
    /// <summary>
    /// 薪酬发放登记查询参数
    /// </summary>
    public class SalaryRegisterQueryDto
    {
        public string Level { get; set; }
        public string OrgId { get; set; }
        public string FirstKindId { get; set; }
        public string SecondKindId { get; set; }
        public string ThirdKindId { get; set; }
    }
}
