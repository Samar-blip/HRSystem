using SqlSugar;

namespace Domain.Entity
{
    //职位权限关联表
    [SugarTable("PositionPermission")]
    public class PositionPermission
    {
        [SugarColumn(IsPrimaryKey = true, IsIdentity = true, ColumnDescription = "关联ID")]
        public int Pp_id { get; set; }

        [SugarColumn(ColumnDataType = "int", IsNullable = false, ColumnDescription = "职位ID")]
        public int P_id { get; set; }

        [SugarColumn(ColumnDataType = "int", IsNullable = false, ColumnDescription = "权限ID")]
        public int Fp_id { get; set; }

        // 导航属性
        [Navigate(NavigateType.ManyToOne, nameof(P_id))]
        public Position Position { get; set; }

        [Navigate(NavigateType.ManyToOne, nameof(Fp_id))]
        public FunctionPermission FunctionPermission { get; set; }
    }
}
