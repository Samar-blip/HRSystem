using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Application.SalaryPaymentMethodService
{
    /// <summary>
    /// 薪酬发放方式查询参数
    /// </summary>
    public class SalaryPaymentMethodQueryDto
    {
        public string Level { get; set; }
        public int Page { get; set; } = 1;
        public int Size { get; set; } = 10;
    }
}
