using SqlSugar;
using System;

namespace Domain.Entity
{
    [SugarTable("Salary_grant")]
    public class SalaryGrant
    {
        [SugarColumn(IsPrimaryKey = true, IsIdentity = true)]
        public short Sgr_id { get; set; }

        [SugarColumn(Length = 30, IsNullable = true)]
        public string Salary_grant_id { get; set; }

        [SugarColumn(Length = 30, IsNullable = true)]
        public string Salary_standard_id { get; set; }

        [SugarColumn(Length = 2, IsNullable = true)]
        public string First_kind_id { get; set; }

        [SugarColumn(Length = 60, IsNullable = true)]
        public string First_kind_name { get; set; }

        [SugarColumn(Length = 2, IsNullable = true)]
        public string Second_kind_id { get; set; }

        [SugarColumn(Length = 60, IsNullable = true)]
        public string Second_kind_name { get; set; }

        [SugarColumn(Length = 2, IsNullable = true)]
        public string Third_kind_id { get; set; }

        [SugarColumn(Length = 60, IsNullable = true)]
        public string Third_kind_name { get; set; }

        [SugarColumn(IsNullable = true)]
        public short? Human_amount { get; set; }

        [SugarColumn(ColumnDataType = "money", IsNullable = true)]
        public decimal? Salary_standard_sum { get; set; }

        [SugarColumn(ColumnDataType = "money", IsNullable = true)]
        public decimal? Salary_paid_sum { get; set; }

        [SugarColumn(Length = 60, IsNullable = true)]
        public string Register { get; set; }

        [SugarColumn(IsNullable = true)]
        public DateTime? Regist_time { get; set; }

        [SugarColumn(Length = 60, IsNullable = true)]
        public string Checker { get; set; }

        [SugarColumn(IsNullable = true)]
        public DateTime? Check_time { get; set; }

        [SugarColumn(IsNullable = true)]
        public short? Check_status { get; set; }
    }
}