using Domain.DTO;
using Domain.Entity;

namespace Application.EngageInterviewService
{
    public interface IEngageInterviewServices
    {
        List<EngageInterviewSelctNumDto> SelctNum(short Ein_id);
        int Add(EngageInterviewAddDto addDto);
        FenYe<EngageInterviewSelctNumDto> SelectStatus(short Interview_status, int pageIndex, int pageSize);
        int Delete(EngageInterviewDeleteDto deleteDto);
        int Update(EngageInterviewUpdateStatusDto statusDto);
        public FenYe<EngageInterviewStatusInfoDto> SelectStatusInfo(short Check_status, int pageIndex, int pageSize);
        FenYe<EngageInterviewReviewStatusDto> SelectReviewStatus(short PassCheckStatus, int pageIndex, int pageSize);
        EngageInterviewReviewStatusDto GetDetailById(short einId);
    }
}
