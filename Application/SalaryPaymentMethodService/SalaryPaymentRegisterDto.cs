using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Application.SalaryPaymentMethodService
{
    public class SalaryPaymentRegisterDto
    {
        public string Level { get; set; }
        public string OrgId { get; set; }
        public string OrgName { get; set; }
        public decimal PaymentAmount { get; set; }
        public string PaymentMonth { get; set; }
        public string Remark { get; set; }
        public string Register { get; set; }
    }
}
