using SqlSugar;

namespace Domain.Entity
{
    [SugarTable("Config_public_char")]
    public class ConfigPublicChar
    {
        [SugarColumn(IsPrimaryKey = true, IsIdentity = true)]
        public short Pbc_id { get; set; }

        [SugarColumn(Length = 60, IsNullable = true)]
        public string Attribute_kind { get; set; }

        [SugarColumn(Length = 60, IsNullable = true)]
        public string Attribute_name { get; set; }
    }
}