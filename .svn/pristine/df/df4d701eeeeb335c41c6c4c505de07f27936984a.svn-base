using Domain.Entity;

namespace Domain.Repository
{
    public interface IConfig_file_first_kindResitory
    {
        /// <summary>
        /// 查询所有
        /// </summary>
        List<ConfigFileFirstKind> select();

        /// <summary>
        /// 根据ID查询
        /// </summary>
        ConfigFileFirstKind GetById(short ffk_id);

        /// <summary>
        /// 添加
        /// </summary>
        int Add(ConfigFileFirstKind entity);

        /// <summary>
        /// 更新
        /// </summary>
        int Update(ConfigFileFirstKind entity);

        /// <summary>
        /// 删除
        /// </summary>
        int Delete(short ffk_id);

        /// <summary>
        /// 检查编号是否存在
        /// </summary>
        bool IsIdExists(string first_kind_id, short? excludeId = null);

        /// <summary>
        /// 检查名称是否存在
        /// </summary>
        bool IsNameExists(string first_kind_name, short? excludeId = null);

        /// <summary>
        /// 检查是否有下级机构
        /// </summary>
        bool HasChildren(string first_kind_id);

        /// <summary>
        /// 获取最大编号
        /// </summary>
        string GetMaxFirstKindId();
    }
}
