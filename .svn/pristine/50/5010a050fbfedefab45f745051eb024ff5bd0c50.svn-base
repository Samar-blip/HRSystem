// 文件位置：Domain/DTO/EngageInterviewStatusInfoDto.cs
using SqlSugar;
using System;

namespace Domain.DTO  // 建议放在 DTO 文件夹
{
    /// <summary>
    /// 录用申请列表 DTO
    /// </summary>
    public class EngageInterviewStatusInfoDto
    {
        // ========== Engage_interview 表字段 ==========
        public int EinId { get; set; }
        public string HumanName { get; set; }
        public short? InterviewAmount { get; set; }
        public string HumanMajorKindId { get; set; }
        public string HumanMajorKindName { get; set; }
        public string HumanMajorId { get; set; }
        public string HumanMajorName { get; set; }
        public string ImageDegree { get; set; }
        public string NativeLanguageDegree { get; set; }
        public string ForeignLanguageDegree { get; set; }
        public string ResponseSpeedDegree { get; set; }
        public string EQDegree { get; set; }
        public string IQDegree { get; set; }
        public string MultiQualityDegree { get; set; }
        public string Register { get; set; }
        public string Checker { get; set; }
        public DateTime? RegisteTime { get; set; }
        public DateTime? CheckTime { get; set; }
        public int? ResumeId { get; set; }
        public string Result { get; set; }
        public string InterviewComment { get; set; }
        public string CheckComment { get; set; }
        public short? InterviewStatus { get; set; }
        public short? CheckStatus { get; set; }

        // ========== Engage_resume 表字段 ==========
        public int ResId { get; set; }
        public string EngageType { get; set; }
        public string HumanAddress { get; set; }
        public string HumanPostcode { get; set; }
        public string HumanTelephone { get; set; }
        public string HumanHomephone { get; set; }
        public string HumanMobilephone { get; set; }
        public string HumanEmail { get; set; }
        public string HumanHobby { get; set; }
        public string HumanSpecility { get; set; }
        public string HumanSex { get; set; }
        public string HumanReligion { get; set; }
        public string HumanParty { get; set; }
        public string HumanNationality { get; set; }
        public string HumanRace { get; set; }
        public DateTime? HumanBirthday { get; set; }
        public int? HumanAge { get; set; }
        public string HumanEducatedDegree { get; set; }
        public int? HumanEducatedYears { get; set; }
        public string HumanEducatedMajor { get; set; }
        public string HumanCollege { get; set; }
        public string HumanIdcard { get; set; }
        public string HumanBirthplace { get; set; }
        public decimal? DemandSalaryStandard { get; set; }
        public string HumanHistoryRecords { get; set; }
        public string Remark { get; set; }
        public string Recomandation { get; set; }
        public string HumanPicture { get; set; }
        public string AttachmentName { get; set; }
        public string ResumeRegister { get; set; }
        public DateTime? RegistTime { get; set; }
        public string ResumeChecker { get; set; }
        public DateTime? CheckTimes { get; set; }
        public short? ResumeInterviewStatus { get; set; }
        public double? TotalPoints { get; set; }
        public short? TestAmount { get; set; }
        public string TestChecker { get; set; }
        public DateTime? TestCheckTime { get; set; }
        public string PassRegister { get; set; }
        public DateTime? PassRegistTime { get; set; }
        public string PassChecker { get; set; }
        public DateTime? PassCheckTime { get; set; }
        public short? PassCheckStatus { get; set; }
        public string PassCheckComment { get; set; }
        public string PassPassComment { get; set; }

        /// <summary>
        /// 是否已申请录用
        /// </summary>
        public bool Applied => PassCheckStatus == 1;
    }
}