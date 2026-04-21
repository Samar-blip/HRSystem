using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Application.SalaryGrantReviewService
{
    public class SalaryGrantReviewQueryDto
    {
        public string SalaryGrantId { get; set; }
        public string OrgName { get; set; }
        public short? CheckStatus { get; set; }
        public int Page { get; set; } = 1;
        public int Size { get; set; } = 10;
    }
}
