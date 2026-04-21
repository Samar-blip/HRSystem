using SqlSugar;
using System;

namespace Domain.Entity
{
    [SugarTable("Engage_exam")]
    public class EngageExam
    {
        [SugarColumn(IsPrimaryKey = true, IsIdentity = true)]
        public short Exa_id { get; set; }

        [SugarColumn(Length = 30, IsNullable = true)]
        public string Exam_number { get; set; }

        [SugarColumn(Length = 2, IsNullable = true)]
        public string Major_kind_id { get; set; }

        [SugarColumn(Length = 60, IsNullable = true)]
        public string Major_kind_name { get; set; }

        [SugarColumn(Length = 2, IsNullable = true)]
        public string Major_id { get; set; }

        [SugarColumn(Length = 60, IsNullable = true)]
        public string Major_name { get; set; }

        [SugarColumn(Length = 60, IsNullable = true)]
        public string Register { get; set; }

        [SugarColumn(IsNullable = true)]
        public DateTime? Regist_time { get; set; }

        [SugarColumn(IsNullable = true)]
        public short? Limite_time { get; set; }
    }
}