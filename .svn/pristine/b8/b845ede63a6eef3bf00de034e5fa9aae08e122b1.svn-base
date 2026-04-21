using SqlSugar;

namespace Domain.Entity
{
    [SugarTable("Config_primary_key")]
    public class ConfigPrimaryKey
    {
        [SugarColumn(IsPrimaryKey = true, IsIdentity = true)]
        public short Prk_id { get; set; }

        [SugarColumn(Length = 60, IsNullable = true)]
        public string Primary_key_table { get; set; }

        [SugarColumn(Length = 60, IsNullable = true)]
        public string Primary_key { get; set; }

        [SugarColumn(Length = 60, IsNullable = true)]
        public string Key_name { get; set; }

        [SugarColumn(IsNullable = true)]
        public bool? Primary_key_status { get; set; }
    }
}