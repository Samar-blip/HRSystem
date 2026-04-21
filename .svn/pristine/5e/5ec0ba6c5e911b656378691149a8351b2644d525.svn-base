using SqlSugar;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Domain.Entity
{
    [SugarTable("Position")]
    public class Position
    {
        [SugarColumn(IsPrimaryKey = true, IsIdentity = true, ColumnDescription = "职位ID")]
        public int P_id { get; set; }

        [SugarColumn(ColumnDataType = "nvarchar", Length = 50, IsNullable = false, ColumnDescription = "职位名称")]
        public string P_name { get; set; }

        [SugarColumn(ColumnDataType = "nvarchar", Length = 200, IsNullable = true, ColumnDescription = "职位描述")]
        public string P_description { get; set; }


        [SugarColumn(ColumnDataType = "int", IsNullable = false, DefaultValue = "1", ColumnDescription = "状态（1:启用,0:禁用）")]
        public int P_status { get; set; }

    }
}
