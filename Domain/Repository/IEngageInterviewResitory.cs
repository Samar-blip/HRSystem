using Domain.Entity;

namespace Domain.Repository
{
    public interface IEngageInterviewResitory
    {
        List<EngageInterview> SelectNum(short Ein_id);
        int Add(EngageInterview engageInterview);
        FenYe<EngageInterview> Selectstatus(short Interview_status, int pageIndex, int pageSize);
        int Delete(EngageInterview interview);
        int Update(EngageInterview engageInterview);
        FenYe<EngageInterview> SelectStatusInfo(short Check_status, int pageIndex, int pageSize);
        int UpdateStatus(EngageInterview engageInterview);
        FenYe<EngageInterview> SelectReviewStatus(short PassCheckStatus, int pageIndex, int pageSize);
        // 新增：根据ID获取详情
        EngageInterview GetDetailById(short einId);
    }
}
