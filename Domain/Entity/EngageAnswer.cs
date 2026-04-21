using SqlSugar;
using System;

namespace Domain.Entity
{
    [SugarTable("Engage_answer")]
    public class EngageAnswer
    {
        [SugarColumn(IsPrimaryKey = true, IsIdentity = true)]
        public short Ans_id { get; set; }

        [SugarColumn(Length = 30, IsNullable = true)]
        public string Answer_number { get; set; }

        [SugarColumn(Length = 30, IsNullable = true)]
        public string Exam_number { get; set; }

        [SugarColumn(IsNullable = true)]
        public short? Resume_id { get; set; }

        [SugarColumn(IsNullable = true)]
        public short? Interview_id { get; set; }

        [SugarColumn(Length = 60, IsNullable = true)]
        public string Human_name { get; set; }

        [SugarColumn(Length = 30, IsNullable = true)]
        public string Human_idcard { get; set; }

        [SugarColumn(Length = 2, IsNullable = true)]
        public string Major_kind_id { get; set; }

        [SugarColumn(Length = 10, IsNullable = true)]
        public string Major_kind_name { get; set; }

        [SugarColumn(Length = 10, IsNullable = true)]
        public string Major_id { get; set; }

        [SugarColumn(Length = 10, IsNullable = true)]
        public string Major_name { get; set; }

        [SugarColumn(IsNullable = true)]
        public DateTime? Test_time { get; set; }

        [SugarColumn(Length = 20, IsNullable = true)]
        public string Use_time { get; set; }

        [SugarColumn(Length = 5, DecimalDigits = 2, IsNullable = true)]
        public decimal? Total_point { get; set; }
    }
}