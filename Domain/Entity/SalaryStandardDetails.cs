using SqlSugar;

namespace Domain.Entity
{
    [SugarTable("Salary_standard_details")]
    public class SalaryStandardDetails
    {
        [SugarColumn(IsPrimaryKey = true, IsIdentity = true)]
        public short Sdt_id { get; set; }

        [SugarColumn(Length = 30, IsNullable = true)]
        public string Standard_id { get; set; }

        [SugarColumn(Length = 60, IsNullable = true)]
        public string Standard_name { get; set; }

        [SugarColumn(IsNullable = true)]
        public short? Item_id { get; set; }

        [SugarColumn(Length = 60, IsNullable = true)]
        public string Item_name { get; set; }

        [SugarColumn(ColumnDataType = "money", IsNullable = true)]
        public decimal? Salary { get; set; }
    }
}