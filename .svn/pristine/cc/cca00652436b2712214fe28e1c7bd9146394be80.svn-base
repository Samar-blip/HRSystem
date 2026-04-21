using SqlSugar;

namespace Domain.Entity
{
    [SugarTable("Config_question_first_kind")]
    public class ConfigQuestionFirstKind
    {
        [SugarColumn(IsPrimaryKey = true, IsIdentity = true)]
        public short Qfk_id { get; set; }

        [SugarColumn(Length = 2, IsNullable = true)]
        public string First_kind_id { get; set; }

        [SugarColumn(Length = 60, IsNullable = true)]
        public string First_kind_name { get; set; }
    }
}