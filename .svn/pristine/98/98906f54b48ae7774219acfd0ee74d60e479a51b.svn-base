using SqlSugar;

namespace Domain.Entity
{
    [SugarTable("Engage_answer_details")]
    public class EngageAnswerDetails
    {
        [SugarColumn(IsPrimaryKey = true, IsIdentity = true)]
        public short And_id { get; set; }

        [SugarColumn(Length = 30, IsNullable = true)]
        public string Answer_number { get; set; }

        [SugarColumn(IsNullable = true)]
        public short? Subject_id { get; set; }

        [SugarColumn(Length = 10, IsNullable = true)]
        public string Answer { get; set; }
    }
}