using Domain.Entity;

namespace Domain.Repository
{
    public interface IEngageresumeRepository
    {
        int Add(EngageResume resume);
        int UpdateCheckStatus(EngageResume resume);
        FenYe<EngageResume> Select(EngageResume queryEntity, int page = 1, int size = 1);
        int AddResume(EngageResume resultDto);
        List<EngageResume> SelectId(short Res_id);
        int UpdateResume(short Res_id, EngageResume engageResume);
        FenYe<EngageResume> SelectCheck(int page = 1, int size = 1);
        List<EngageResume> SelectName(string human_name);
        int UpdatePassStatus(EngageResume engageResume);
      
    }

}
