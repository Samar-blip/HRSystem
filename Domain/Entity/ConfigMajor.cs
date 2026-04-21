using SqlSugar;

namespace Domain.Entity
{
    [SugarTable("Config_major")]
    public class ConfigMajor
    {
        [SugarColumn(IsPrimaryKey = true, IsIdentity = true)]
        public short Mak_id { get; set; }

        [SugarColumn(Length = 2, IsNullable = true)]
        public string Major_kind_id { get; set; }

        [SugarColumn(Length = 60, IsNullable = true)]
        public string Major_kind_name { get; set; }

        [SugarColumn(Length = 2, IsNullable = true)]
        public string Major_id { get; set; }

        [SugarColumn(Length = 60, IsNullable = true)]
        public string Major_name { get; set; }

        [SugarColumn(IsNullable = true)]
        public short? Test_amount { get; set; }
    }
}