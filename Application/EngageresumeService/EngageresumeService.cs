using Application.Common;
using AutoMapper;
using Domain.Entity;
using Domain.Repository;

namespace Application.EngageresumeService
{
    public class EngageresumeService : IEngageresumeService
    {
        private readonly IEngageresumeRepository _resumeRepository;
        private readonly IMapper _mapper;
        private readonly IEmailService _emailService;  // 添加邮件服务

        public EngageresumeService(IEngageresumeRepository resumeRepository, IMapper mapper, IEmailService emailService)
        {
            _resumeRepository = resumeRepository;
            _mapper = mapper;
            _emailService = emailService;
        }

        /// <summary>
        /// 添加职位申请
        /// </summary>
        public int Add(EngageresumeAddDto applyDto)
        {
            var resume = _mapper.Map<EngageResume>(applyDto);
            resume.Regist_time = DateTime.Now;
            resume.Check_status = 0; // 待审核
            resume.Interview_status = 0; // 未面试

            return _resumeRepository.Add(resume);
        }
        public int AddResume(EngageResumeResultDto resultDto)
        {
            var resume = _mapper.Map<EngageResume>(resultDto);
            resume.Regist_time = DateTime.Now;
            resume.Check_status = 0;
            resume.Interview_status = 0;

            var result = _resumeRepository.AddResume(resume);

            if (result == 0)
            {
                return 0;
            }

            return result;
        }



        /// <summary>
        /// 查询职位申请列表
        /// </summary>



        public FenYe<EngageresumeSelectDto> Select(EngageresumeSelectConditionDto selectConditionDto, int page = 1, int size = 1)
        {
            if (string.IsNullOrEmpty(selectConditionDto.Human_major_name))
            {
                throw new ArgumentException("职位名称不能为空");
            }

            // 将查询参数DTO转换为实体
            var queryEntity = _mapper.Map<EngageResume>(selectConditionDto);

            // 调用Repository获取实体数据
            var fenYeEntity = _resumeRepository.Select(queryEntity, page, size);

            // 将实体列表转换为结果DTO（包含所有字段）
            var fenYeDto = new FenYe<EngageresumeSelectDto>
            {
                Total = fenYeEntity.Total,
                Data = _mapper.Map<List<EngageresumeSelectDto>>(fenYeEntity.Data)
            };

            return fenYeDto;
        }

        public FenYe<EngageresumeSelectCheckDto> SelectCheck(int page = 1, int size = 1)
        {
            try
            {
                // 创建一个空的实体对象
                var engageResume = new EngageResume();

                // 调用 Repository 层获取数据
                var fenYeEntity = _resumeRepository.SelectCheck(page, size);

                // 使用 Map 将实体列表转换为 DTO 列表
                var fenYeDto = new FenYe<EngageresumeSelectCheckDto>
                {
                    Total = fenYeEntity.Total,
                    Data = _mapper.Map<List<EngageresumeSelectCheckDto>>(fenYeEntity.Data)
                };

                return fenYeDto;
            }
            catch (Exception ex)
            {
                throw new Exception($"查询复核通过的简历失败: {ex.Message}");
            }
        }

        public List<EngageresumeSelectIdDto> SelectId(short Res_id)
        {
            // Repository 返回的是 List<EngageResume>
            var resumeList = _resumeRepository.SelectId(Res_id);

            if (resumeList == null || resumeList.Count == 0)
            {
                return new List<EngageresumeSelectIdDto>();
            }

            // 取第一条记录
            var resume = resumeList.FirstOrDefault();

            if (resume == null)
            {
                return new List<EngageresumeSelectIdDto>();
            }

            // 将实体映射为DTO
            var result = _mapper.Map<EngageresumeSelectIdDto>(resume);

            return new List<EngageresumeSelectIdDto> { result };
        }

        public List<EngageresumeSelectIdDto> SelectName(string human_name)
        {
            var resumeList = _resumeRepository.SelectName(human_name);

            // 使用 AutoMapper 转换为 DTO
            var dtoList = _mapper.Map<List<EngageresumeSelectIdDto>>(resumeList);

            return dtoList;
        }






        public int UpdateCheckStatus(short Res_id, EngageresumeUpStatusDto statusDto)
        {
            try
            {
                // 手动创建实体，避免AutoMapper命名问题
                var engageResume = new EngageResume
                {
                    Res_id = Res_id,
                    Check_status = statusDto.CheckStatus,
                    Pass_checker = statusDto.PassChecker,
                    Pass_check_time = statusDto.PassCheckTime,
                    Recomandation = statusDto.Recomandation
                };

                var result = _resumeRepository.UpdateCheckStatus(engageResume);
                return result;
            }
            catch (Exception ex)
            {
                throw new Exception($"更新复核状态失败: {ex.Message}");
            }
        }

        public int UpdatePassStatus(EngageresumeStatusDto statusDto)
        {
            var en = _mapper.Map<EngageResume>(statusDto);
            Console.WriteLine($"ResumeId: {statusDto.Res_id}");
            Console.WriteLine($"Pass_check_status: {statusDto.Pass_check_status}");
            Console.WriteLine($"Pass_checkComment: {statusDto.Pass_passComment}");

            var result = _resumeRepository.UpdatePassStatus(en);

            // 如果更新成功，发送邮件通知
            if (result > 0)
            {
                // 获取简历信息用于邮件内容
                var resume = _resumeRepository.SelectId((short)statusDto.Res_id).FirstOrDefault();
                if (resume != null && !string.IsNullOrEmpty(resume.Human_email))
                {
                    var resultText = statusDto.Pass_check_status == 6 ? "通过" : "不通过";
                    var position = $"{resume.Human_major_kind_name} - {resume.Human_major_name}";

                    // 异步发送邮件，不阻塞主流程
                    Task.Run(async () =>
                    {
                        await _emailService.SendApprovalResultEmailAsync(
                            resume.Human_email,
                            resume.Human_name,
                            position,
                            resultText,
                            statusDto.Pass_passComment
                        );
                    });
                }
            }

            return result;
        }

        public int UpdateResume(short Res_id, EngageresumeUpdateInfoDto updateDto)
        {
            var engageResume = _mapper.Map<EngageResume>(updateDto);
            engageResume.Res_id = Res_id;

            return _resumeRepository.UpdateResume(Res_id, engageResume);

        }
    }
}

