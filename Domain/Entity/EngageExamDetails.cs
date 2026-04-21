using SqlSugar;

namespace Domain.Entity
{
    [SugarTable("Engage_exam_details")]
    public class EngageExamDetails
    {
        [SugarColumn(IsPrimaryKey = true, IsIdentity = true)]
        public short Exd_id { get; set; }

        [SugarColumn(Length = 30, IsNullable = true)]
        public string Exam_number { get; set; }

        [SugarColumn(Length = 2, IsNullable = true)]
        public string First_kind_id { get; set; }

        [SugarColumn(Length = 60, IsNullable = true)]
        public string First_kind_name { get; set; }

        [SugarColumn(Length = 2, IsNullable = true)]
        public string Second_kind_id { get; set; }

        [SugarColumn(Length = 60, IsNullable = true)]
        public string Second_kind_name { get; set; }

        [SugarColumn(IsNullable = true)]
        public short? Question_amount { get; set; }
    }
}