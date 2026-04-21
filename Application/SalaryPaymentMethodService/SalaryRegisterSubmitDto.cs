using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Application.SalaryPaymentMethodService
{
    /// <summary>
    /// 提交参数DTO
    /// </summary>
    public class SalaryRegisterSubmitDto
    {
        public string SalaryBillNo { get; set; }
        public string Level { get; set; }
        public string OrgId { get; set; }
        public string OrgName { get; set; }
        public string FirstKindId { get; set; }
        public string SecondKindId { get; set; }
        public string ThirdKindId { get; set; }
        public string Register { get; set; }
        public List<SalaryPersonSubmitDto> PersonList { get; set; }
    }
}
