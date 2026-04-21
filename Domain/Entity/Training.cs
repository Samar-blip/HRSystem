using SqlSugar;
using System;

namespace Domain.Entity
{
    [SugarTable("Training")]
    public class Training
    {
        [SugarColumn(IsPrimaryKey = true, IsIdentity = true)]
        public short Tra_id { get; set; }

        [SugarColumn(Length = 2, IsNullable = true)]
        public string Major_kind_id { get; set; }

        [SugarColumn(Length = 60, IsNullable = true)]
        public string Major_kind_name { get; set; }

        [SugarColumn(Length = 2, IsNullable = true)]
        public string Major_id { get; set; }

        [SugarColumn(Length = 60, IsNullable = true)]
        public string Major_name { get; set; }

        [SugarColumn(Length = 30, IsNullable = true)]
        public string Human_id { get; set; }

        [SugarColumn(Length = 60, IsNullable = true)]
        public string Human_name { get; set; }

        [SugarColumn(Length = 60, IsNullable = true)]
        public string Training_item { get; set; }

        [SugarColumn(IsNullable = true)]
        public DateTime? Training_time { get; set; }

        [SugarColumn(IsNullable = true)]
        public int? Training_hour { get; set; }

        [SugarColumn(Length = 60, IsNullable = true)]
        public string Training_degree { get; set; }

        [SugarColumn(Length = 60, IsNullable = true)]
        public string Register { get; set; }

        [SugarColumn(Length = 60, IsNullable = true)]
        public string Checker { get; set; }

        [SugarColumn(IsNullable = true)]
        public DateTime? Regist_time { get; set; }

        [SugarColumn(IsNullable = true)]
        public DateTime? Check_time { get; set; }

        [SugarColumn(IsNullable = true)]
        public short? Checkstatus { get; set; }

        [SugarColumn(ColumnDataType = "text", IsNullable = true)]
        public string Remark { get; set; }
    }
}