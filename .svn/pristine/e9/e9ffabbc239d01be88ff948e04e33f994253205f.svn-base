using SqlSugar;
using System;

namespace Domain.Entity
{
    [SugarTable("Engage_subjects")]
    public class EngageSubjects
    {
        [SugarColumn(IsPrimaryKey = true, IsIdentity = true)]
        public short Sub_id { get; set; }

        [SugarColumn(Length = 2, IsNullable = true)]
        public string First_kind_id { get; set; }

        [SugarColumn(Length = 60, IsNullable = true)]
        public string First_kind_name { get; set; }

        [SugarColumn(Length = 2, IsNullable = true)]
        public string Second_kind_id { get; set; }

        [SugarColumn(Length = 60, IsNullable = true)]
        public string Second_kind_name { get; set; }

        [SugarColumn(Length = 60, IsNullable = true)]
        public string Register { get; set; }

        [SugarColumn(IsNullable = true)]
        public DateTime? Regist_time { get; set; }

        [SugarColumn(Length = 60, IsNullable = true)]
        public string Derivation { get; set; }

        [SugarColumn(ColumnDataType = "text", IsNullable = true)]
        public string Content { get; set; }

        [SugarColumn(ColumnDataType = "text", IsNullable = true)]
        public string Key_a { get; set; }

        [SugarColumn(ColumnDataType = "text", IsNullable = true)]
        public string Key_b { get; set; }

        [SugarColumn(ColumnDataType = "text", IsNullable = true)]
        public string Key_c { get; set; }

        [SugarColumn(ColumnDataType = "text", IsNullable = true)]
        public string Key_d { get; set; }

        [SugarColumn(ColumnDataType = "text", IsNullable = true)]
        public string Key_e { get; set; }

        [SugarColumn(Length = 10, IsNullable = true)]
        public string Correct_key { get; set; }

        [SugarColumn(Length = 60, IsNullable = true)]
        public string Changer { get; set; }

        [SugarColumn(IsNullable = true)]
        public DateTime? Change_time { get; set; }
    }
}