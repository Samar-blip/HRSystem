using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Application.ConfigFileThirdKindService
{
    public interface IConfigFileThirdKindService
    {
        /// <summary>
        /// 根据I级和II级机构ID查询III级机构（下拉框用）
        /// </summary>
        List<ConfigFileThirdKindSelectDto> SelectThirdKind(string firstId, string secondId);

        /// <summary>
        /// 查询所有III级机构
        /// </summary>
        List<ConfigFileThirdKindDto> GetAll();

        /// <summary>
        /// 根据ID查询
        /// </summary>
        ConfigFileThirdKindDto GetById(short ftk_id);

        /// <summary>
        /// 生成新编号（基于选中的II级机构）
        /// </summary>
        string GenerateThirdKindId(string firstKindId, string secondKindId);

        /// <summary>
        /// 添加
        /// </summary>
        int AddThirdKind(ConfigFileThirdKindAddDto dto);

        /// <summary>
        /// 修改
        /// </summary>
        int UpdateThirdKind(ConfigFileThirdKindUpdateDto dto);

        /// <summary>
        /// 删除
        /// </summary>
        int DeleteThirdKind(short ftk_id);
    }
}