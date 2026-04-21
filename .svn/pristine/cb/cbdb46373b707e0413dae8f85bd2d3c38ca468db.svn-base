using SqlSugar;

namespace Domain.Entity
{
    [SugarTable("Config_question_second_kind")]
    public class ConfigQuestionSecondKind
    {
        [SugarColumn(IsPrimaryKey = true, IsIdentity = true)]
        public short Qsk_id { get; set; }

        [SugarColumn(Length = 2, IsNullable = true)]
        public string First_kind_id { get; set; }

        [SugarColumn(Length = 60, IsNullable = true)]
        public string First_kind_name { get; set; }

        [SugarColumn(Length = 2, IsNullable = true)]
        public string Second_kind_id { get; set; }

        [SugarColumn(Length = 60, IsNullable = true)]
        public string Second_kind_name { get; set; }
    }
}