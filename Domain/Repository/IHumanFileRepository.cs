using Domain.Entity;

namespace Domain.Repository
{
    /// <summary>
    /// 人力资源档案仓储接口
    /// </summary>
    public interface IHumanFileRepository
    {
        // 基本CRUD
        int Add(HumanFile entity);
        int Update(HumanFile entity);
        int Delete(short id);

        // 查询
        HumanFile GetById(short id);
        HumanFile GetByHumanId(string humanId);
        List<HumanFile> GetList(string keyword = "", short? checkStatus = null);
        //已经删除的档案信息
        List<HumanFile> GetDeletedList(string keyword = "");
        int GetTotalCount(string keyword = "", short? checkStatus = null);

        // 档案操作
        int LogicDelete(short id, string deleter);
        int Recover(short id, string recoverer);
        int Check(short id, short status, string checker, string checkComment = "");

        // 工具方法
        string GenerateHumanId();
        bool IsHumanIdExists(string humanId);
        public FenYe<HumanFile> SelectInfo(
        string first_kind_name,
        string second_kind_name,
        string third_kind_name,
        DateTime? startDate,
        DateTime? endDate,
        int pageSize,
        int pageNum);
    }
}