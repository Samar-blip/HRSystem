using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Application.SalaryPaymentMethodService
{
    public class OrgPersonQueryDto
    {
        public string Level { get; set; }
        public string OrgId { get; set; }
        public int Page { get; set; } = 1;
        public int Size { get; set; } = 10;
    }
}
