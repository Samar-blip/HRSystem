using SqlSugar;

namespace Domain.Entity
{
    [SugarTable("Salary_grant_details")]
    public class SalaryGrantDetails
    {
        [SugarColumn(IsPrimaryKey = true, IsIdentity = true)]
        public short Grd_id { get; set; }

        [SugarColumn(Length = 30, IsNullable = true)]
        public string Salary_grant_id { get; set; }

        [SugarColumn(Length = 30, IsNullable = true)]
        public string Human_id { get; set; }

        [SugarColumn(Length = 60, IsNullable = true)]
        public string Human_name { get; set; }

        [SugarColumn(ColumnDataType = "money", IsNullable = true)]
        public decimal? Bouns_sum { get; set; }

        [SugarColumn(ColumnDataType = "money", IsNullable = true)]
        public decimal? Sale_sum { get; set; }

        [SugarColumn(ColumnDataType = "money", IsNullable = true)]
        public decimal? Deduct_sum { get; set; }

        [SugarColumn(ColumnDataType = "money", IsNullable = true)]
        public decimal? Salary_standard_sum { get; set; }

        [SugarColumn(ColumnDataType = "money", IsNullable = true)]
        public decimal? Salary_paid_sum { get; set; }
    }
}