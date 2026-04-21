using Domain.Entity;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Domain.Repository
{
    public interface ISalaryStandardRepository
    {
        // 基本CRUD
        int Add(SalaryStandard entity);
        int Update(SalaryStandard entity);
        int Delete(short ssd_id);

        // 查询
        SalaryStandard GetById(short ssd_id);
        SalaryStandard GetByStandardId(string standardId);
        List<SalaryStandard> GetList(string keyword = "", short? checkStatus = null);
        int GetTotalCount(string keyword = "", short? checkStatus = null);
        List<SalaryStandard> GetListWithTime(string keyword = "", short? checkStatus = null, string startTime = "", string endTime = "");
        int GetTotalCountWithTime(string keyword = "", short? checkStatus = null, string startTime = "", string endTime = "");

        // 下拉框查询（只返回必要字段）
        List<SalaryStandard> GetSelectList();

        // 复核相关
        int Check(short ssd_id, short status, string checker, string checkComment = "");

        // 工具方法
        string GenerateStandardId();
        bool IsStandardIdExists(string standardId, short? excludeId = null);
        bool IsStandardNameExists(string standardName, short? excludeId = null);

        int AddDetails(List<SalaryStandardDetails> details);
        List<SalaryStandardDetails> GetDetailsByStandardId(string standardId);
        int DeleteDetailsByStandardId(string standardId);
        void BeginTran();
        void CommitTran();
        void RollbackTran();
    }
}
