using Domain.Entity;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Domain.Repository
{
    public interface IConfigFileSecondKindRepository
    {

        List<ConfigFileSecondKind> SelectII(string firstKindId);
        List<ConfigFileSecondKind> GetAll();
        ConfigFileSecondKind GetById(short fsk_id);
        int Add(ConfigFileSecondKind entity);
        int Update(ConfigFileSecondKind entity);
        int Delete(short fsk_id);

   
        bool IsIdExists(string secondKindId, short? excludeId = null);
        /// <summary>
        /// 检查同一I级机构下编号是否存在
        /// </summary>
        bool IsIdExistsInFirstKind(string firstKindId, string secondKindId, short? excludeId = null);
        bool IsIdExists(string secondKindId, int? excludeId = null);



        bool IsNameExists(string secondKindName, short? excludeId = null);
    
        bool IsNameExistsInFirstKind(string firstKindId, string secondKindName, short? excludeId = null);

        /// <summary>
        /// 检查是否有下级机构（III级机构）
        /// </summary>
        bool HasChildren(string secondKindId);

        /// <summary>
        /// 获取指定I级机构下的最大编号
        /// </summary>
        string GetMaxSecondKindIdByFirstKind(string firstKindId);
    }
}
