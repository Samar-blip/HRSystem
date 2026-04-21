using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Application.SalaryGrantReviewService
{
    public class SalaryGrantReviewDetailDto
    {
        public int SgrId { get; set; }
        public string SalaryGrantId { get; set; }
        public string SalaryStandardId { get; set; }
        public string FirstKindName { get; set; }
        public string SecondKindName { get; set; }
        public string ThirdKindName { get; set; }
        public int HumanAmount { get; set; }
        public decimal? SalaryStandardSum { get; set; }
        public decimal? SalaryPaidSum { get; set; }
        public string Register { get; set; }
        public string RegistTime { get; set; }
        public short? CheckStatus { get; set; }
        public string CheckTime { get; set; }
        public string Checker { get; set; }
    }
}
