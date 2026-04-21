using Domain.Entity;

namespace Application.HumanFileService
{
    public interface IHumanFileService
    {
        int Add(HumanFileAddDto addDto);
        int Update(HumanFileUpdateDto updateDto);
        FenYe<HumanFileSelectDto> Select(int page, int size, string keyword = "", short? checkStatus = null);
        //查询已经删除的档案信息
        FenYe<HumanFileSelectDto> SelectDeleted(int page, int size, string keyword = "");
        HumanFileSelectDto GetById(short id);
        HumanFileDetailDto GetDetailById(short id);
        int Check(short id, short status, string checker, string checkComment = "");
        int Delete(short id, string deleter);
        int Recover(short id, string recoverer);
        int DeletePermanently(short id);
        //查询可以调动的信息
        public FenYe<HumanFileSelectDto> SelectInfo(
           string? first_kind_name,
           string? second_kind_name,
           string? third_kind_name,
           DateTime? startDate,
           DateTime? endDate,
           int pageSize,
           int pageNum);
        // 日志相关
        FenYe<HumanFileDigSelectDto> GetHistory(int page, int size, string humanId);
    }
}
