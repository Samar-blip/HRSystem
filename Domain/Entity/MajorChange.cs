using SqlSugar;
using System;

namespace Domain.Entity
{
    [SugarTable("Cajor_change")]
    public class MajorChange
    {
        [SugarColumn(IsPrimaryKey = true, IsIdentity = true)]
        public short Mch_id { get; set; }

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

        [SugarColumn(Length = 2, IsNullable = true)]
        public string Major_kind_id { get; set; }

        [SugarColumn(Length = 60, IsNullable = true)]
        public string Major_kind_name { get; set; }

        [SugarColumn(Length = 2, IsNullable = true)]
        public string Major_id { get; set; }

        [SugarColumn(Length = 60, IsNullable = true)]
        public string Major_name { get; set; }

        [SugarColumn(Length = 2, IsNullable = true)]
        public string New_first_kind_id { get; set; }

        [SugarColumn(Length = 60, IsNullable = true)]
        public string New_first_kind_name { get; set; }

        [SugarColumn(Length = 2, IsNullable = true)]
        public string New_second_kind_id { get; set; }

        [SugarColumn(Length = 60, IsNullable = true)]
        public string New_second_kind_name { get; set; }

        [SugarColumn(Length = 2, IsNullable = true)]
        public string New_third_kind_id { get; set; }

        [SugarColumn(Length = 60, IsNullable = true)]
        public string New_third_kind_name { get; set; }

        [SugarColumn(Length = 2, IsNullable = true)]
        public string New_major_kind_id { get; set; }

        [SugarColumn(Length = 60, IsNullable = true)]
        public string New_major_kind_name { get; set; }

        [SugarColumn(Length = 2, IsNullable = true)]
        public string New_major_id { get; set; }

        [SugarColumn(Length = 60, IsNullable = true)]
        public string New_major_name { get; set; }

        [SugarColumn(Length = 30, IsNullable = true)]
        public string Human_id { get; set; }

        [SugarColumn(Length = 60, IsNullable = true)]
        public string Human_name { get; set; }

        [SugarColumn(Length = 30, IsNullable = true)]
        public string Salary_standard_id { get; set; }

        [SugarColumn(Length = 60, IsNullable = true)]
        public string Salary_standard_name { get; set; }

        [SugarColumn(ColumnDataType = "money", IsNullable = true)]
        public decimal? Salary_sum { get; set; }

        [SugarColumn(Length = 30, IsNullable = true)]
        public string New_salary_standard_id { get; set; }

        [SugarColumn(Length = 60, IsNullable = true)]
        public string New_salary_standard_name { get; set; }

        [SugarColumn(ColumnDataType = "money", IsNullable = true)]
        public decimal? New_salary_sum { get; set; }

        [SugarColumn(ColumnDataType = "text", IsNullable = true)]
        public string Change_reason { get; set; }

        [SugarColumn(ColumnDataType = "text", IsNullable = true)]
        public string Check_reason { get; set; }

        [SugarColumn(IsNullable = true)]
        public short? Check_status { get; set; }

        [SugarColumn(Length = 60, IsNullable = true)]
        public string Register { get; set; }

        [SugarColumn(Length = 60, IsNullable = true)]
        public string Checker { get; set; }

        [SugarColumn(IsNullable = true)]
        public DateTime? Regist_time { get; set; }

        [SugarColumn(IsNullable = true)]
        public DateTime? Check_time { get; set; }
    }
}