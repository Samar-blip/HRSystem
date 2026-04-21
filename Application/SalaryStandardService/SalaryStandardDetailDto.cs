using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Application.SalaryStandardService
{
    public class SalaryStandardDetailDto : SalaryStandardDto
    {
        public List<SalaryStandardDetailsDto> Details { get; set; }
    }
}
