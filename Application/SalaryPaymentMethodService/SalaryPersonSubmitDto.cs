using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Application.SalaryPaymentMethodService
{
    /// <summary>
    /// 人员提交DTO
    /// </summary>
    // SalaryPersonSubmitDto.cs
    public class SalaryPersonSubmitDto
    {
        public string HumanId { get; set; }
        public string HumanName { get; set; }
        public Dictionary<string, decimal> ItemValues { get; set; }
        public decimal BonusAmount { get; set; }
        public decimal SalesPerformance { get; set; }
        public decimal DeductAmount { get; set; }
        public decimal FinalAmount { get; set; }
    }
}
