using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Application.ConfigFileSecondKindService
{
    public interface IConfigFileSecondKindService
    {
        /// <summary>
        /// 根据I级机构ID查询II级机构（下拉框用）
        /// </summary>
        List<ConfigFileSecondKindSelectDto> SelectSecondKind(string firstKindId);

        /// <summary>
        /// 查询所有II级机构
        /// </summary>
        List<ConfigFileSecondKindDto> GetAll();

        /// <summary>
        /// 根据ID查询
        /// </summary>
        ConfigFileSecondKindDto GetById(short fsk_id);

        /// <summary>
        /// 生成新编号（基于选中的I级机构）
        /// </summary>
        string GenerateSecondKindId(string firstKindId);

        /// <summary>
        /// 添加
        /// </summary>
        int AddSecondKind(ConfigFileSecondKindAddDto dto);

        /// <summary>
        /// 修改
        /// </summary>
        int UpdateSecondKind(ConfigFileSecondKindUpdateDto dto);

        /// <summary>
        /// 删除
        /// </summary>
        int DeleteSecondKind(short fsk_id);
    }
}
