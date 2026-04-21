using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Application.SalaryGrantQueryService
{
    public class SalaryGrantQueryDto
    {
        public string SalaryGrantId { get; set; }
        public string Keyword { get; set; }
        public string StartTime { get; set; }
        public string EndTime { get; set; }
        public int Page { get; set; } = 1;
        public int Size { get; set; } = 10;
    }
}
