using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Application.EngageresumeService
{
    public class EngageResumeResultDto
    {
        // ============== 职位信息 ==============
        public string Human_major_kind_name { get; set; }  // 销售
        public string Human_major_kind_id { get; set; }
        public string Human_major_name { get; set; }       // 总经理
        public string Human_major_id { get; set; }
        public string Engage_type { get; set; }            // 社会招聘

        // ============== 基本信息 ==============
        public string Human_name { get; set; }             // 姓名
        public string Human_sex { get; set; }              // 男
        public string Human_email { get; set; }            // EMAIL
        public string Human_telephone { get; set; }        // 电话
        public string Human_homephone { get; set; }        // 家庭电话
        public string Human_mobilephone { get; set; }      // 手机
        public string Human_address { get; set; }          // 住址
        public string Human_postcode { get; set; }         // 邮编

        // ============== 个人属性 ==============
        public string Human_nationality { get; set; }      // 国籍 --请选择--
        public string Human_birthplace { get; set; }       // 出生地
        public DateTime? Human_birthday { get; set; }      // 生日
        public string Human_race { get; set; }             // 民族 --请选择--
        public string Human_religion { get; set; }         // 宗教信仰 无
        public string Human_party { get; set; }            // 政治面貌 --请选择--
        public string Human_idcard { get; set; }           // 身份证号码
        public short? Human_age { get; set; }              // 年龄

        // ============== 教育信息 ==============
        public string Human_college { get; set; }          // 毕业院校
        public string Human_educated_degree { get; set; }  // 学历 --请选择--
        public short? Human_educated_years { get; set; }   // 教育年限 --请选择--
        public string Human_educated_major { get; set; }   // 学历专业 --请选择--

        // ============== 特长爱好 ==============
        public string Human_specility { get; set; }        // 特长 --请选择--
        public string Human_hobby { get; set; }            // 爱好 --请选择--

        // ============== 薪酬要求 ==============
        public decimal? Demand_salary_standard { get; set; } // 薪酬要求

        // ============== 履历备注 ==============
        public string Human_history_records { get; set; }  // 个人履历
        public string Remark { get; set; }                 // 备注

        // ============== 系统信息 ==============
        public string Register { get; set; }               // 登记人
        public DateTime? Regist_time { get; set; }         // 注册时间 2026-3-12 15:16:35
    }
}
