using SqlSugar;
namespace Domain.Entity
{
    [SugarTable("Users")]
    public class Users
    {
        [SugarColumn(IsPrimaryKey = true, IsIdentity = true)]
        public int U_id { get; set; }
        public string U_name { get; set; }
        public string U_true_name { get; set; }
        public string U_password { get; set; }
        [SugarColumn(ColumnDataType = "int", IsNullable = false, ColumnDescription = "职位ID")]
        public int P_id { get; set; }

        // 导航属性
        [Navigate(NavigateType.ManyToOne, nameof(P_id))]
        public Position Position { get; set; }
    }
}
