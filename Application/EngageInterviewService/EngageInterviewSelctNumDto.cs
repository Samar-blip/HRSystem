using SqlSugar;
using System;

 namespace Domain.Entity
{
    /// <summary>
    /// 面试表 - 对应数据库表 engage_interview
    /// </summary>
   
    public class EngageInterviewSelctNumDto
    {
        /// <summary>
        /// 主键，自动增长
        /// </summary>
        [SugarColumn(ColumnName = "ein_id", IsPrimaryKey = true, IsIdentity = true)]
        public short Ein_id { get; set; }

        /// <summary>
        /// 姓名
        /// </summary>
        [SugarColumn(ColumnName = "human_name", Length = 60, IsNullable = true)]
        public string? Human_name { get; set; }

        /// <summary>
        /// 面试次数
        /// </summary>
        [SugarColumn(ColumnName = "interview_amount", IsNullable = true)]
        public short? Interview_amount { get; set; }

        /// <summary>
        /// 职位分类ID
        /// </summary>
        [SugarColumn(ColumnName = "human_major_kind_id", Length = 2, IsNullable = true)]
        public string? Human_major_kind_id { get; set; }

        /// <summary>
        /// 职位分类名称
        /// </summary>
        [SugarColumn(ColumnName = "human_major_kind_name", Length = 30, IsNullable = true)]
        public string? Human_major_kind_name { get; set; }

        /// <summary>
        /// 职位ID
        /// </summary>
        [SugarColumn(ColumnName = "human_major_id", Length = 2, IsNullable = true)]
        public string? Human_major_id { get; set; }

        /// <summary>
        /// 职位名称
        /// </summary>
        [SugarColumn(ColumnName = "human_major_name", Length = 30, IsNullable = true)]
        public string? Human_major_name { get; set; }

        /// <summary>
        /// 形象评价
        /// </summary>
        [SugarColumn(ColumnName = "image_degree", Length = 20, IsNullable = true)]
        public string? Image_degree { get; set; }

        /// <summary>
        /// 口才评价
        /// </summary>
        [SugarColumn(ColumnName = "native_language_degree", Length = 20, IsNullable = true)]
        public string? Native_language_degree { get; set; }

        /// <summary>
        /// 外语口语能力
        /// </summary>
        [SugarColumn(ColumnName = "foreign_language_degree", Length = 20, IsNullable = true)]
        public string? Foreign_language_degree { get; set; }

        /// <summary>
        /// 应变能力
        /// </summary>
        [SugarColumn(ColumnName = "response_speed_degree", Length = 20, IsNullable = true)]
        public string? Response_speed_degree { get; set; }

        /// <summary>
        /// EQ等级
        /// </summary>
        [SugarColumn(ColumnName = "EQ_degree", Length = 20, IsNullable = true)]
        public string? EQ_degree { get; set; }

        /// <summary>
        /// IQ等级
        /// </summary>
        [SugarColumn(ColumnName = "IQ_degree", Length = 20, IsNullable = true)]
        public string? IQ_degree { get; set; }

        /// <summary>
        /// 综合素质
        /// </summary>
        [SugarColumn(ColumnName = "multi_quality_degree", Length = 20, IsNullable = true)]
        public string? Multi_quality_degree { get; set; }

        /// <summary>
        /// 面试人
        /// </summary>
        [SugarColumn(ColumnName = "register", Length = 60, IsNullable = true)]
        public string? Register { get; set; }

        /// <summary>
        /// 筛选人
        /// </summary>
        [SugarColumn(ColumnName = "checker", Length = 60, IsNullable = true)]
        public string? Checker { get; set; }

        /// <summary>
        /// 面试时间
        /// </summary>
        [SugarColumn(ColumnName = "regist_time", IsNullable = true)]
        public DateTime? Regist_time { get; set; }

        /// <summary>
        /// 筛选时间
        /// </summary>
        [SugarColumn(ColumnName = "check_time", IsNullable = true)]
        public DateTime? Check_time { get; set; }

        /// <summary>
        /// 简历编号
        /// </summary>
        [SugarColumn(ColumnName = "resume_id", IsNullable = true)]
        public short? Resume_id { get; set; }

        /// <summary>
        /// 面试结果
        /// </summary>
        [SugarColumn(ColumnName = "result", Length = 20, IsNullable = true)]
        public string? Result { get; set; }

        /// <summary>
        /// 面试评价
        /// </summary>
        [SugarColumn(ColumnName = "interview_comment", ColumnDataType = "text", IsNullable = true)]
        public string? Interview_comment { get; set; }

        /// <summary>
        /// 筛选评价
        /// </summary>
        [SugarColumn(ColumnName = "check_comment", ColumnDataType = "text", IsNullable = true)]
        public string? Check_comment { get; set; }

        /// <summary>
        /// 面试状态
        /// </summary>
        [SugarColumn(ColumnName = "interview_status", IsNullable = true)]
        public short? Interview_status { get; set; }

        /// <summary>
        /// 筛选状态
        /// </summary>
        [SugarColumn(ColumnName = "check_status", IsNullable = true)]
        public short? Check_status { get; set; }
    }
}