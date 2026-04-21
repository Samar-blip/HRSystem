using AutoMapper;
using Domain.DTO;
using Domain.Entity;
using Domain.Repository;

namespace Application.EngageInterviewService
{
    public class EngageInterviewServices : IEngageInterviewServices
    {
        private readonly IEngageInterviewResitory interviewResitory;
        private readonly IMapper _mapper;

        public EngageInterviewServices(IEngageInterviewResitory interviewResitory, IMapper mapper)
        {
            this.interviewResitory = interviewResitory;  // ✅ 加上 this
            _mapper = mapper;
        }

        public int Add(EngageInterviewAddDto addDto)
        {
            var interview = _mapper.Map<EngageInterview>(addDto);
            // 调用 Repository 添加数据
            int result = interviewResitory.Add(interview);

            return result;
        }

        public int Delete(EngageInterviewDeleteDto deleteDto)
        {
            var interview = _mapper.Map<EngageInterview>(deleteDto);

            // 执行删除
            int result = interviewResitory.Delete(interview);

            return result;
        }

        public EngageInterviewReviewStatusDto GetDetailById(short einId)
        {
            var entity = interviewResitory.GetDetailById(einId);

            if (entity == null)
            {
                return null;
            }

            // 转换为 DTO
            return new EngageInterviewReviewStatusDto
            {
                // Interview 表字段
                EinId = entity.Ein_id,
                HumanName = entity.Human_name,
                InterviewAmount = entity.Interview_amount,
                HumanMajorKindId = entity.Human_major_kind_id,
                HumanMajorKindName = entity.Human_major_kind_name,
                HumanMajorId = entity.Human_major_id,
                HumanMajorName = entity.Human_major_name,
                ImageDegree = entity.Image_degree,
                NativeLanguageDegree = entity.Native_language_degree,
                ForeignLanguageDegree = entity.Foreign_language_degree,
                ResponseSpeedDegree = entity.Response_speed_degree,
                EQDegree = entity.EQ_degree,
                IQDegree = entity.IQ_degree,
                MultiQualityDegree = entity.Multi_quality_degree,
                Register = entity.Register,
                Checker = entity.Checker,
                RegisteTime = entity.Regist_time,
                CheckTime = entity.Check_time,
                ResumeId = entity.Resume_id,
                Result = entity.Result,
                InterviewComment = entity.Interview_comment,
                CheckComment = entity.Check_comment,
                InterviewStatus = entity.Interview_status,
                CheckStatus = entity.Check_status,

                // Resume 表字段
                ResId = entity.Resume.Res_id,
                EngageType = entity.Resume.Engage_type,
                HumanAddress = entity.Resume.Human_address,
                HumanPostcode = entity.Resume.Human_postcode,
                HumanTelephone = entity.Resume.Human_telephone,
                HumanHomephone = entity.Resume.Human_homephone,
                HumanMobilephone = entity.Resume.Human_mobilephone,
                HumanEmail = entity.Resume.Human_email,
                HumanHobby = entity.Resume.Human_hobby,
                HumanSpecility = entity.Resume.Human_specility,
                HumanSex = entity.Resume.Human_sex,
                HumanReligion = entity.Resume.Human_religion,
                HumanParty = entity.Resume.Human_party,
                HumanNationality = entity.Resume.Human_nationality,
                HumanRace = entity.Resume.Human_race,
                HumanBirthday = entity.Resume.Human_birthday,
                HumanAge = entity.Resume.Human_age,
                HumanEducatedDegree = entity.Resume.Human_educated_degree,
                HumanEducatedYears = entity.Resume.Human_educated_years,
                HumanEducatedMajor = entity.Resume.Human_educated_major,
                HumanCollege = entity.Resume.Human_college,
                HumanIdcard = entity.Resume.Human_idcard,
                HumanBirthplace = entity.Resume.Human_birthplace,
                DemandSalaryStandard = entity.Resume.Demand_salary_standard,
                HumanHistoryRecords = entity.Resume.Human_history_records,
                Remark = entity.Resume.Remark,
                Recomandation = entity.Resume.Recomandation,
                HumanPicture = entity.Resume.Human_picture,
                AttachmentName = entity.Resume.Attachment_name,
                ResumeRegister = entity.Resume.Register,
                RegistTime = entity.Resume.Regist_time,
                ResumeChecker = entity.Resume.Checker,
                CheckTimes = entity.Resume.Check_time,
                ResumeInterviewStatus = entity.Resume.Interview_status,
                TotalPoints = entity.Resume.Total_points,
                TestAmount = entity.Resume.Test_amount,
                TestChecker = entity.Resume.Test_checker,
                TestCheckTime = entity.Resume.Test_check_time,
                PassRegister = entity.Resume.Pass_register,
                PassRegistTime = entity.Resume.Pass_regist_time,
                PassChecker = entity.Resume.Pass_checker,
                PassCheckTime = entity.Resume.Pass_check_time,
                PassCheckStatus = entity.Resume.Pass_check_status,
                PassCheckComment = entity.Resume.Pass_checkComment,
                PassPassComment = entity.Resume.Pass_passComment
            };
        }

        public List<EngageInterviewSelctNumDto> SelctNum(short Ein_id)
        {
            var interviewList = interviewResitory.SelectNum(Ein_id);
            return _mapper.Map<List<EngageInterviewSelctNumDto>>(interviewList);
        }

        public FenYe<EngageInterviewReviewStatusDto> SelectReviewStatus(short PassCheckStatus, int pageIndex, int pageSize)
        {
            var result = interviewResitory.SelectReviewStatus(PassCheckStatus, pageIndex, pageSize);

            // 手动转换为 DTO
            var dtoList = result.Data.Select(i => new EngageInterviewReviewStatusDto
            {
                // Interview 表字段
                EinId = i.Ein_id,
                HumanName = i.Human_name,
                InterviewAmount = i.Interview_amount,
                HumanMajorKindId = i.Human_major_kind_id,
                HumanMajorKindName = i.Human_major_kind_name,
                HumanMajorId = i.Human_major_id,
                HumanMajorName = i.Human_major_name,
                ImageDegree = i.Image_degree,
                NativeLanguageDegree = i.Native_language_degree,
                ForeignLanguageDegree = i.Foreign_language_degree,
                ResponseSpeedDegree = i.Response_speed_degree,
                EQDegree = i.EQ_degree,
                IQDegree = i.IQ_degree,
                MultiQualityDegree = i.Multi_quality_degree,
                Register = i.Register,
                Checker = i.Checker,
                RegisteTime = i.Regist_time,
                CheckTime = i.Check_time,
                ResumeId = i.Resume_id,
                Result = i.Result,
                InterviewComment = i.Interview_comment,
                CheckComment = i.Check_comment,
                InterviewStatus = i.Interview_status,
                CheckStatus = i.Check_status,

                // Resume 表字段
                ResId = i.Resume.Res_id,
                EngageType = i.Resume.Engage_type,
                HumanAddress = i.Resume.Human_address,
                HumanPostcode = i.Resume.Human_postcode,
                HumanTelephone = i.Resume.Human_telephone,
                HumanHomephone = i.Resume.Human_homephone,
                HumanMobilephone = i.Resume.Human_mobilephone,
                HumanEmail = i.Resume.Human_email,
                HumanHobby = i.Resume.Human_hobby,
                HumanSpecility = i.Resume.Human_specility,
                HumanSex = i.Resume.Human_sex,
                HumanReligion = i.Resume.Human_religion,
                HumanParty = i.Resume.Human_party,
                HumanNationality = i.Resume.Human_nationality,
                HumanRace = i.Resume.Human_race,
                HumanBirthday = i.Resume.Human_birthday,
                HumanAge = i.Resume.Human_age,
                HumanEducatedDegree = i.Resume.Human_educated_degree,
                HumanEducatedYears = i.Resume.Human_educated_years,
                HumanEducatedMajor = i.Resume.Human_educated_major,
                HumanCollege = i.Resume.Human_college,
                HumanIdcard = i.Resume.Human_idcard,
                HumanBirthplace = i.Resume.Human_birthplace,
                DemandSalaryStandard = i.Resume.Demand_salary_standard,
                HumanHistoryRecords = i.Resume.Human_history_records,
                Remark = i.Resume.Remark,
                Recomandation = i.Resume.Recomandation,
                HumanPicture = i.Resume.Human_picture,
                AttachmentName = i.Resume.Attachment_name,
                ResumeRegister = i.Resume.Register,
                RegistTime = i.Resume.Regist_time,
                ResumeChecker = i.Resume.Checker,
                CheckTimes = i.Resume.Check_time,
                ResumeInterviewStatus = i.Resume.Interview_status,
                TotalPoints = i.Resume.Total_points,
                TestAmount = i.Resume.Test_amount,
                TestChecker = i.Resume.Test_checker,
                TestCheckTime = i.Resume.Test_check_time,
                PassRegister = i.Resume.Pass_register,
                PassRegistTime = i.Resume.Pass_regist_time,
                PassChecker = i.Resume.Pass_checker,
                PassCheckTime = i.Resume.Pass_check_time,
                PassCheckStatus = i.Resume.Pass_check_status,
                PassCheckComment = i.Resume.Pass_checkComment,
                PassPassComment = i.Resume.Pass_passComment
            }).ToList();

            // 返回 DTO 分页结果
            return new FenYe<EngageInterviewReviewStatusDto>
            {
                Total = result.Total,
                Data = dtoList
            };

        }

        public FenYe<EngageInterviewSelctNumDto> SelectStatus(short Interview_status, int pageIndex, int pageSize)
        {
            var fenYe = interviewResitory.Selectstatus(Interview_status, pageIndex, pageSize);

            var dtoList = _mapper.Map<List<EngageInterviewSelctNumDto>>(fenYe.Data);

            return new FenYe<EngageInterviewSelctNumDto>
            {
                Total = fenYe.Total,
                Data = dtoList
            };
        }

        public FenYe<EngageInterviewStatusInfoDto> SelectStatusInfo(short Check_status, int pageIndex, int pageSize)
        {
            // 1. 从 Repository 获取实体数据（带导航属性）
            var entityPage = interviewResitory.SelectStatusInfo(Check_status, pageIndex, pageSize);

            if (entityPage.Data == null || !entityPage.Data.Any())
            {
                return new FenYe<EngageInterviewStatusInfoDto>
                {
                    Data = new List<EngageInterviewStatusInfoDto>(),
                    Total = 0
                };
            }

            // 2. 将实体转换为 DTO
            var dtoList = entityPage.Data.Select(interview => new EngageInterviewStatusInfoDto
            {
                // ========== 面试表字段映射 ==========
                EinId = interview.Ein_id,
                HumanName = interview.Human_name,
                InterviewAmount = interview.Interview_amount,
                HumanMajorKindId = interview.Human_major_kind_id,
                HumanMajorKindName = interview.Human_major_kind_name,
                HumanMajorId = interview.Human_major_id,
                HumanMajorName = interview.Human_major_name,
                ImageDegree = interview.Image_degree,
                NativeLanguageDegree = interview.Native_language_degree,
                ForeignLanguageDegree = interview.Foreign_language_degree,
                ResponseSpeedDegree = interview.Response_speed_degree,
                EQDegree = interview.EQ_degree,
                IQDegree = interview.IQ_degree,
                MultiQualityDegree = interview.Multi_quality_degree,
                Register = interview.Register,
                Checker = interview.Checker,
                RegisteTime = interview.Regist_time,
                CheckTime = interview.Check_time,
                ResumeId = interview.Resume_id,
                Result = interview.Result,
                InterviewComment = interview.Interview_comment,
                CheckComment = interview.Check_comment,
                InterviewStatus = interview.Interview_status,
                CheckStatus = interview.Check_status,

                // ========== 简历表字段映射（通过导航属性） ==========
                ResId = interview.Resume?.Res_id ?? 0,
                EngageType = interview.Resume?.Engage_type,
                HumanAddress = interview.Resume?.Human_address,
                HumanPostcode = interview.Resume?.Human_postcode,
                HumanTelephone = interview.Resume?.Human_telephone,
                HumanHomephone = interview.Resume?.Human_homephone,
                HumanMobilephone = interview.Resume?.Human_mobilephone,
                HumanEmail = interview.Resume?.Human_email,
                HumanHobby = interview.Resume?.Human_hobby,
                HumanSpecility = interview.Resume?.Human_specility,
                HumanSex = interview.Resume?.Human_sex,
                HumanReligion = interview.Resume?.Human_religion,
                HumanParty = interview.Resume?.Human_party,
                HumanNationality = interview.Resume?.Human_nationality,
                HumanRace = interview.Resume?.Human_race,
                HumanBirthday = interview.Resume?.Human_birthday,
                HumanAge = interview.Resume?.Human_age,
                HumanEducatedDegree = interview.Resume?.Human_educated_degree,
                HumanEducatedYears = interview.Resume?.Human_educated_years,
                HumanEducatedMajor = interview.Resume?.Human_educated_major,
                HumanCollege = interview.Resume?.Human_college,
                HumanIdcard = interview.Resume?.Human_idcard,
                HumanBirthplace = interview.Resume?.Human_birthplace,
                DemandSalaryStandard = interview.Resume?.Demand_salary_standard,
                HumanHistoryRecords = interview.Resume?.Human_history_records,
                Remark = interview.Resume?.Remark,
                Recomandation = interview.Resume?.Recomandation,
                HumanPicture = interview.Resume?.Human_picture,
                AttachmentName = interview.Resume?.Attachment_name,
                ResumeRegister = interview.Resume?.Register,
                RegistTime = interview.Resume?.Regist_time,
                ResumeChecker = interview.Resume?.Checker,
                CheckTimes = interview.Resume?.Check_time,
                ResumeInterviewStatus = interview.Resume?.Interview_status,
                TotalPoints = interview.Resume?.Total_points,
                TestAmount = interview.Resume?.Test_amount,
                TestChecker = interview.Resume?.Test_checker,
                TestCheckTime = interview.Resume?.Test_check_time,
                PassRegister = interview.Resume?.Pass_register,
                PassRegistTime = interview.Resume?.Pass_regist_time,
                PassChecker = interview.Resume?.Pass_checker,
                PassCheckTime = interview.Resume?.Pass_check_time,
                PassCheckStatus = interview.Resume?.Pass_check_status,
                PassCheckComment = interview.Resume?.Pass_checkComment,
                PassPassComment = interview.Resume?.Pass_passComment
            }).ToList();

            return new FenYe<EngageInterviewStatusInfoDto>
            {
                Data = dtoList,
                Total = entityPage.Total
            };
        }


        public int Update(EngageInterviewUpdateStatusDto statusDto)
        {
            var interview = _mapper.Map<EngageInterview>(statusDto);
            int result = interviewResitory.Update(interview);

            return result;
        }
    }
}
