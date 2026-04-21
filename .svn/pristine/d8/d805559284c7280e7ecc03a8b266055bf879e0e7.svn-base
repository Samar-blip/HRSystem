using SqlSugar;
using System.Collections.Generic;

namespace Domain.Entity
{
    public class FunctionPermission
    {
        [SugarColumn(IsPrimaryKey = true, IsIdentity = true)]
        public int Fp_id { get; set; }

        public string Fp_name { get; set; }

        public string Fp_path { get; set; }

        public int Fp_parentid { get; set; }

        // 添加子菜单集合（用于树形结构）
        [SugarColumn(IsIgnore = true)]
        public List<FunctionPermission> Children { get; set; } = new List<FunctionPermission>();
    }
}