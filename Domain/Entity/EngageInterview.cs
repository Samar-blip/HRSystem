using SqlSugar;
using System;

namespace Domain.Entity
{
    [SugarTable("Engage_interview")]
    public class EngageInterview
    {
        [SugarColumn(IsPrimaryKey = true, IsIdentity = true)]
        public short Ein_id { get; set; }

        [SugarColumn(Length = 60, IsNullable = true)]
        public string Human_name { get; set; }

        [SugarColumn(IsNullable = true)]
        public short? Interview_amount { get; set; }

        [SugarColumn(Length = 2, IsNullable = true)]
        public string Human_major_kind_id { get; set; }

        [SugarColumn(Length = 30, IsNullable = true)]
        public string Human_major_kind_name { get; set; }

        [SugarColumn(Length = 2, IsNullable = true)]
        public string Human_major_id { get; set; }

        [SugarColumn(Length = 30, IsNullable = true)]
        public string Human_major_name { get; set; }

        [SugarColumn(Length = 20, IsNullable = true)]
        public string Image_degree { get; set; }

        [SugarColumn(Length = 20, IsNullable = true)]
        public string Native_language_degree { get; set; }

        [SugarColumn(Length = 20, IsNullable = true)]
        public string Foreign_language_degree { get; set; }

        [SugarColumn(Length = 20, IsNullable = true)]
        public string Response_speed_degree { get; set; }

        [SugarColumn(Length = 20, IsNullable = true)]
        public string EQ_degree { get; set; }

        [SugarColumn(Length = 20, IsNullable = true)]
        public string IQ_degree { get; set; }

        [SugarColumn(Length = 20, IsNullable = true)]
        public string Multi_quality_degree { get; set; }

        [SugarColumn(Length = 60, IsNullable = true)]
        public string Register { get; set; }

        [SugarColumn(Length = 60, IsNullable = true)]
        public string Checker { get; set; }

        [SugarColumn(IsNullable = true)]
        public DateTime? Regist_time { get; set; }

        [SugarColumn(IsNullable = true)]
        public DateTime? Check_time { get; set; }

        [SugarColumn(IsNullable = true)]
        public short? Resume_id { get; set; }

        [SugarColumn(Length = 20, IsNullable = true)]
        public string Result { get; set; }

        [SugarColumn(ColumnDataType = "text", IsNullable = true)]
        public string Interview_comment { get; set; }

        [SugarColumn(ColumnDataType = "text", IsNullable = true)]
        public string Check_comment { get; set; }

        [SugarColumn(IsNullable = true)]
        public short? Interview_status { get; set; }

        [SugarColumn(IsNullable = true)]
        public short? Check_status { get; set; }
        [SugarColumn(IsIgnore = true)]  // 告诉 SqlSugar 这个字段不映射到数据库

        [Navigate(NavigateType.OneToOne, nameof(Resume_id))]
        public EngageResume Resume { get; set; }
    }
}