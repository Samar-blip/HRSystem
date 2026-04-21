using SqlSugar;
using System;

namespace Domain.Entity
{
    [SugarTable("Engage_major_release")]
    public class EngageMajorRelease
    {
        [SugarColumn(IsPrimaryKey = true, IsIdentity = true)]
        public short Mre_id { get; set; }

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

        [SugarColumn(IsNullable = true)]
        public short? Human_amount { get; set; }

        [SugarColumn(Length = 60, IsNullable = true)]
        public string Engage_type { get; set; }

        [SugarColumn(IsNullable = true)]
        public DateTime? Deadline { get; set; }

        [SugarColumn(Length = 60, IsNullable = true)]
        public string Register { get; set; }

        [SugarColumn(Length = 60, IsNullable = true)]
        public string Changer { get; set; }

        [SugarColumn(IsNullable = true)]
        public DateTime? Regist_time { get; set; }

        [SugarColumn(IsNullable = true)]
        public DateTime? Change_time { get; set; }

        [SugarColumn(ColumnDataType = "text", IsNullable = true)]
        public string Major_describe { get; set; }

        [SugarColumn(ColumnDataType = "text", IsNullable = true)]
        public string Engage_required { get; set; }
    }
}