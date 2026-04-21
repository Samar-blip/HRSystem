using SqlSugar;

namespace Domain.Entity
{
    [SugarTable("Config_file_third_kind")]
    public class ConfigFileThirdKind
    {
        [SugarColumn(IsPrimaryKey = true, IsIdentity = true)]
        public short Ftk_id { get; set; }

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

        [SugarColumn(ColumnDataType = "text", IsNullable = true)]
        public string Third_kind_sale_id { get; set; }

        [SugarColumn(Length = 2, IsNullable = true)]
        public string Third_kind_is_retail { get; set; }
    }
}