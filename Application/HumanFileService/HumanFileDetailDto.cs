using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Application.HumanFileService
{
    public class HumanFileDetailDto
    {
        // ============== 主键 ==============
        public short Huf_id { get; set; }
        public string Human_id { get; set; }

        // ============== 机构信息 ==============
        public string First_kind_id { get; set; }
        public string First_kind_name { get; set; }
        public string Second_kind_id { get; set; }
        public string Second_kind_name { get; set; }
        public string Third_kind_id { get; set; }
        public string Third_kind_name { get; set; }
        //档案附件
        public string? Attachment_name { get; set; }

        // ============== 职位信息 ==============
        public string Human_major_kind_id { get; set; }
        public string Human_major_kind_name { get; set; }
        public string Human_major_id { get; set; }
        public string Hunma_major_name { get; set; }
        public string Human_pro_designation { get; set; }

        // ============== 个人信息 ==============
        public string Human_name { get; set; }
        public string Human_sex { get; set; }
        public string Human_email { get; set; }
        public string Human_telephone { get; set; }
        public string Human_qq { get; set; }
        public string Human_mobilephone { get; set; }
        public string Human_address { get; set; }
        public string Human_postcode { get; set; }
        public string Human_nationality { get; set; }
        public string Human_birthplace { get; set; }
        public DateTime? Human_birthday { get; set; }
        public string Human_race { get; set; }
        public string Human_religion { get; set; }
        public string Human_party { get; set; }
        public string Human_id_card { get; set; }
        public string Human_society_security_id { get; set; }
        public short? Human_age { get; set; }
        public string Human_picture { get; set; }

        // ============== 教育信息 ==============
        public string Human_educated_degree { get; set; }
        public short? Human_educated_years { get; set; }
        public string Human_educated_major { get; set; }

        // ============== 薪酬信息 ==============
        public string Salary_standard_id { get; set; }
        public string Salary_standard_name { get; set; }
        public string Human_bank { get; set; }
        public string Human_account { get; set; }

        // ============== 特长爱好 ==============
        public string Human_speciality { get; set; }
        public string Human_hobby { get; set; }

        // ============== 履历备注 ==============
        public string Human_histroy_records { get; set; }
        public string Human_family_membership { get; set; }
        public string Remark { get; set; }

        // ============== 系统信息 ==============
        public string Register { get; set; }
        public DateTime? Regist_time { get; set; }
        public string Checker { get; set; }
        public DateTime? Check_time { get; set; }
        public short? Check_status { get; set; }
        public bool? Human_file_status { get; set; }
        public short? File_chang_amount { get; set; }
    
}
}
