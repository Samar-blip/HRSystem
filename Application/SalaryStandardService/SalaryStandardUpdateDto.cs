using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Application.SalaryStandardService
{
    public class SalaryStandardUpdateDto
    {
        public short Ssd_id { get; set; }
        public string Standard_id { get; set; }
        public string Standard_name { get; set; }
        public string Designer { get; set; }
        public string Changer { get; set; }
        public decimal? Salary_sum { get; set; }
        public string Remark { get; set; }
        public List<SalaryStandardDetailsDto> Details { get; set; }
    }
}
