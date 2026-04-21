using SqlSugar;

namespace Domain.Entity
{
    [SugarTable("Engage_resume")]
    public class EngageResume
    {
        [SugarColumn(IsPrimaryKey = true, IsIdentity = true)]
        public short Res_id { get; set; }

        [SugarColumn(Length = 60, IsNullable = true)]
        public string Human_name { get; set; }

        [SugarColumn(Length = 30, IsNullable = true)]
        public string Engage_type { get; set; }

        [SugarColumn(Length = 200, IsNullable = true)]
        public string Human_address { get; set; }

        [SugarColumn(Length = 10, IsNullable = true)]
        public string Human_postcode { get; set; }

        [SugarColumn(Length = 2, IsNullable = true)]
        public string Human_major_kind_id { get; set; }

        [SugarColumn(Length = 60, IsNullable = true)]
        public string Human_major_kind_name { get; set; }

        [SugarColumn(Length = 2, IsNullable = true)]
        public string Human_major_id { get; set; }

        [SugarColumn(Length = 60, IsNullable = true)]
        public string Human_major_name { get; set; }

        [SugarColumn(Length = 60, IsNullable = true)]
        public string Human_telephone { get; set; }

        [SugarColumn(Length = 60, IsNullable = true)]
        public string Human_homephone { get; set; }

        [SugarColumn(Length = 60, IsNullable = true)]
        public string Human_mobilephone { get; set; }

        [SugarColumn(Length = 60, IsNullable = true)]
        public string Human_email { get; set; }

        [SugarColumn(Length = 200, IsNullable = true)]
        public string Human_hobby { get; set; }

        [SugarColumn(Length = 200, IsNullable = true)]
        public string Human_specility { get; set; }

        [SugarColumn(Length = 2, IsNullable = true)]
        public string Human_sex { get; set; }

        [SugarColumn(Length = 60, IsNullable = true)]
        public string Human_religion { get; set; }

        [SugarColumn(Length = 60, IsNullable = true)]
        public string Human_party { get; set; }

        [SugarColumn(Length = 60, IsNullable = true)]
        public string Human_nationality { get; set; }

        [SugarColumn(Length = 60, IsNullable = true)]
        public string Human_race { get; set; }

        [SugarColumn(IsNullable = true)]
        public DateTime? Human_birthday { get; set; }

        [SugarColumn(IsNullable = true)]
        public short? Human_age { get; set; }

        [SugarColumn(Length = 60, IsNullable = true)]
        public string Human_educated_degree { get; set; }

        [SugarColumn(IsNullable = true)]
        public short? Human_educated_years { get; set; }

        [SugarColumn(Length = 60, IsNullable = true)]
        public string Human_educated_major { get; set; }

        [SugarColumn(Length = 60, IsNullable = true)]
        public string Human_college { get; set; }

        [SugarColumn(Length = 60, IsNullable = true)]
        public string Human_idcard { get; set; }

        [SugarColumn(Length = 200, IsNullable = true)]
        public string Human_birthplace { get; set; }

        [SugarColumn(Length = 15, DecimalDigits = 2, IsNullable = true)]
        public decimal? Demand_salary_standard { get; set; }

        [SugarColumn(ColumnDataType = "text", IsNullable = true)]
        public string Human_history_records { get; set; }

        [SugarColumn(ColumnDataType = "text", IsNullable = true)]
        public string Remark { get; set; }

        [SugarColumn(ColumnDataType = "text", IsNullable = true)]
        public string Recomandation { get; set; }

        [SugarColumn(Length = 60, IsNullable = true)]
        public string Human_picture { get; set; }

        [SugarColumn(Length = 60, IsNullable = true)]
        public string Attachment_name { get; set; }

        [SugarColumn(IsNullable = true)]
        public short? Check_status { get; set; }

        [SugarColumn(Length = 60, IsNullable = true)]
        public string Register { get; set; }

        [SugarColumn(IsNullable = true)]
        public DateTime? Regist_time { get; set; }

        [SugarColumn(Length = 60, IsNullable = true)]
        public string Checker { get; set; }

        [SugarColumn(IsNullable = true)]
        public DateTime? Check_time { get; set; }

        [SugarColumn(IsNullable = true)]
        public short? Interview_status { get; set; }

        [SugarColumn(IsNullable = true)]
        public double? Total_points { get; set; }

        [SugarColumn(IsNullable = true)]
        public short? Test_amount { get; set; }

        [SugarColumn(Length = 60, IsNullable = true)]
        public string Test_checker { get; set; }

        [SugarColumn(IsNullable = true)]
        public DateTime? Test_check_time { get; set; }

        [SugarColumn(Length = 60, IsNullable = true)]
        public string Pass_register { get; set; }

        [SugarColumn(IsNullable = true)]
        public DateTime? Pass_regist_time { get; set; }

        [SugarColumn(Length = 60, IsNullable = true)]
        public string Pass_checker { get; set; }

        [SugarColumn(IsNullable = true)]
        public DateTime? Pass_check_time { get; set; }

        [SugarColumn(IsNullable = true)]
        public short? Pass_check_status { get; set; }

        [SugarColumn(Length = 60, IsNullable = true)]
        public string Pass_checkComment { get; set; }

        [SugarColumn(Length = 60, IsNullable = true)]
        public string Pass_passComment { get; set; }
        [Navigate(NavigateType.OneToOne, nameof(EngageInterview.Resume_id))]
        public EngageInterview Interview { get; set; }
        // 🔥 导航属性配置：指向 EngageInterview
     
    }
}