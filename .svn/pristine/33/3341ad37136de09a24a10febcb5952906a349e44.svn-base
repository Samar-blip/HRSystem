using Domain.Entity;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Domain.Repository
{
    public interface IConfigFilethirdKindRepository
    {
        List<ConfigFileThirdKind> SelectIII(string firstId, string secondId);
        List<ConfigFileThirdKind> GetAll();
        ConfigFileThirdKind GetById(short ftk_id);
        int Add(ConfigFileThirdKind entity);
        int Update(ConfigFileThirdKind entity);
        int Delete(short ftk_id);

        /// <summary>
        /// 检查同一II级机构下编号是否存在
        /// </summary>
        bool IsIdExistsInSecondKind(string firstKindId, string secondKindId, string thirdKindId, short? excludeId = null);

        /// <summary>
        /// 检查同一II级机构下名称是否存在
        /// </summary>
        bool IsNameExistsInSecondKind(string firstKindId, string secondKindId, string thirdKindName, short? excludeId = null);

        /// <summary>
        /// 获取指定II级机构下的最大编号
        /// </summary>
        string GetMaxThirdKindIdBySecondKind(string firstKindId, string secondKindId);
    }
}