using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Application.EngageresumeService
{
    /// <summary>
    /// 职位申请
    /// </summary>
    public class EngageresumeAddDto
    {
        // 基本信息
        public string Human_name { get; set; }          // 姓名
        public string Engage_type { get; set; }         // 招聘类型
        public string Human_sex { get; set; }           // 性别
        public string Human_email { get; set; }         // 邮箱
        public string Human_telephone { get; set; }     // 电话
        public string Human_mobilephone { get; set; }   // 手机
        public string Human_address { get; set; }       // 地址
        public string Human_postcode { get; set; }      // 邮编
        public string Human_nationality { get; set; }   // 国籍
        public string Human_race { get; set; }          // 民族
        public string Human_religion { get; set; }      // 宗教信仰
        public string Human_party { get; set; }         // 政治面貌
        public string Human_idcard { get; set; }        // 身份证号
        public DateTime? Human_birthday { get; set; }   // 出生日期
        public short? Human_age { get; set; }           // 年龄
        public string Human_educated_degree { get; set; } // 学历
        public short? Human_educated_years { get; set; }  // 教育年限
        public string Human_educated_major { get; set; }  // 专业
        public string Human_college { get; set; }          // 毕业院校
        public string Human_specility { get; set; }        // 特长
        public string Human_hobby { get; set; }            // 爱好
        public decimal? Demand_salary_standard { get; set; } // 期望薪资
        public string Human_history_records { get; set; }     // 工作经历
        public string Remark { get; set; }                     // 备注
        public string Recomandation { get; set; }              // 推荐意见

        // 职位相关信息
        public string Human_major_kind_id { get; set; }        // 职位分类ID
        public string Human_major_kind_name { get; set; }      // 职位分类名称
        public string Human_major_id { get; set; }             // 职位ID
        public string Human_major_name { get; set; }           // 职位名称


        // 登记信息
        public string Register { get; set; }                    // 登记人
    }
}
