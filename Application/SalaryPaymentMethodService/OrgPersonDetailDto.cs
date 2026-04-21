using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Application.SalaryPaymentMethodService
{
    public class OrgPersonDetailDto
    {
        public short Huf_id { get; set; }
        public string Human_id { get; set; }
        public string Human_name { get; set; }
        public string Human_sex { get; set; }
        public string First_kind_name { get; set; }
        public string Second_kind_name { get; set; }
        public string Third_kind_name { get; set; }
        public string Salary_standard_id { get; set; }
        public string Salary_standard_name { get; set; }
        public decimal? Salary_sum { get; set; }
        public decimal? Paid_salary_sum { get; set; }
        public string Human_mobilephone { get; set; }
        public DateTime? Regist_time { get; set; }
    }
}
