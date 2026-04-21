using SqlSugar;

namespace Domain.Entity
{
    [SugarTable("Config_major_kind")]
    public class ConfigMajorKind
    {
        [SugarColumn(IsPrimaryKey = true, IsIdentity = true)]
        public short Mfk_id { get; set; }

        [SugarColumn(Length = 2, IsNullable = true)]
        public string Major_kind_id { get; set; }

        [SugarColumn(Length = 60, IsNullable = true)]
        public string Major_kind_name { get; set; }
    }
}