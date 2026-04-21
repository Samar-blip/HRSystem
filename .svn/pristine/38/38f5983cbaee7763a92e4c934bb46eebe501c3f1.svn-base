using SqlSugar;

namespace Domain.Entity
{
    [SugarTable("Config_file_second_kind")]
    public class ConfigFileSecondKind
    {
        [SugarColumn(IsPrimaryKey = true, IsIdentity = true)]
        public short Fsk_id { get; set; }

        [SugarColumn(Length = 2, IsNullable = true)]
        public string First_kind_id { get; set; }

        [SugarColumn(Length = 60, IsNullable = true)]
        public string First_kind_name { get; set; }

        [SugarColumn(Length = 2, IsNullable = true)]
        public string Second_kind_id { get; set; }

        [SugarColumn(Length = 60, IsNullable = true)]
        public string Second_kind_name { get; set; }

        [SugarColumn(ColumnDataType = "text", IsNullable = true)]
        public string Second_salary_id { get; set; }

        [SugarColumn(ColumnDataType = "text", IsNullable = true)]
        public string Second_sale_id { get; set; }
    }
}