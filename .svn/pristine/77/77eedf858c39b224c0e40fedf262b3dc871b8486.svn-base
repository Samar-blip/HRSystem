using Domain.Entity;

namespace Application.EngageresumeService
{
    public interface IEngageresumeService
    {
        /// <summary>
        /// 添加职位申请
        /// </summary>
        int Add(EngageresumeAddDto applyDto);
        /// <summary>
        /// 添加简历
        /// </summary>
        /// <param name="resultDto"></param>
        /// <returns></returns>
        int AddResume(EngageResumeResultDto resultDto);

        /// <summary>
        /// 查询职位申请列表
        /// </summary>
        public FenYe<EngageresumeSelectDto> Select(EngageresumeSelectConditionDto selectConditionDto, int page = 1, int size = 1);

        /// <summary>
        /// 根据ID查询职位申请详情
        /// </summary>
        List<EngageresumeSelectIdDto> SelectId(short Res_id);

        /// <summary>
        /// 更新审核状态
        /// </summary>
        int UpdateCheckStatus(short Res_id, EngageresumeUpStatusDto statusDto);
        int UpdateResume(short Res_id, EngageresumeUpdateInfoDto updateDto);
        FenYe<EngageresumeSelectCheckDto> SelectCheck(int page = 1, int size = 1);
        public List<EngageresumeSelectIdDto> SelectName(string human_name);
        public int UpdatePassStatus(EngageresumeStatusDto statusDto);
      
    }
}
