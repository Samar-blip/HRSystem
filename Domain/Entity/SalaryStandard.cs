using SqlSugar;
using System;

namespace Domain.Entity
{
    [SugarTable("Salary_standard")]
    public class SalaryStandard
    {
        [SugarColumn(IsPrimaryKey = true, IsIdentity = true)]
        public short Ssd_id { get; set; }

        [SugarColumn(Length = 30, IsNullable = true)]
        public string Standard_id { get; set; }

        [SugarColumn(Length = 60, IsNullable = true)]
        public string Standard_name { get; set; }

        [SugarColumn(Length = 60, IsNullable = true)]
        public string Designer { get; set; }

        [SugarColumn(Length = 60, IsNullable = true)]
        public string Register { get; set; }

        [SugarColumn(Length = 60, IsNullable = true)]
        public string Checker { get; set; }

        [SugarColumn(Length = 60, IsNullable = true)]
        public string Changer { get; set; }

        [SugarColumn(IsNullable = true)]
        public DateTime? Regist_time { get; set; }

        [SugarColumn(IsNullable = true)]
        public DateTime? Check_time { get; set; }

        [SugarColumn(IsNullable = true)]
        public DateTime? Change_time { get; set; }

        [SugarColumn(ColumnDataType = "money", IsNullable = true)]
        public decimal? Salary_sum { get; set; }

        [SugarColumn(IsNullable = true)]
        public short? Check_status { get; set; }

        [SugarColumn(IsNullable = true)]
        public short? Change_status { get; set; }

        [SugarColumn(ColumnDataType = "text", IsNullable = true)]
        public string Check_comment { get; set; }

        [SugarColumn(ColumnDataType = "text", IsNullable = true)]
        public string Remark { get; set; }
    }
}