using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

using SqlSugar;

namespace Domain.Entity
{
    [SugarTable("Config_file_first_kind")]
    public class ConfigFileFirstKind
    {
        [SugarColumn(IsPrimaryKey = true, IsIdentity = true)]
        public short Ffk_id { get; set; }

        [SugarColumn(Length = 2, IsNullable = true)]
        public string First_kind_id { get; set; }

        [SugarColumn(Length = 60, IsNullable = true)]
        public string First_kind_name { get; set; }

        [SugarColumn(ColumnDataType = "text", IsNullable = true)]
        public string First_kind_salary_id { get; set; }

        [SugarColumn(ColumnDataType = "text", IsNullable = true)]
        public string First_kind_sale_id { get; set; }
    }
}
