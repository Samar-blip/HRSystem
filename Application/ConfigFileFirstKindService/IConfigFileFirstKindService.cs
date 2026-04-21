using Domain.Entity;

namespace Application.ConfigFileFirstKindService
{
    public interface IConfigFileFirstKindService
    {
        /// <summary>
        /// 查询所有（列表）
        /// </summary>
        List<ConfigFileFirstKindDto> GetAll();

        /// <summary>
        /// 下拉框查询
        /// </summary>
        List<ConfigFileFirstKindSelectDto> select();

        /// <summary>
        /// 根据ID查询
        /// </summary>
        ConfigFileFirstKindDto GetById(short ffk_id);

        /// <summary>
        /// 生成编号
        /// </summary>
        string GenerateFirstKindId();

        /// <summary>
        /// 添加
        /// </summary>
        int AddFirstkingd(ConfigFileFirstKindAddDto configFileFirstKind);

        /// <summary>
        /// 修改
        /// </summary>
        int UpdateFirstkingd(ConfigFileFirstKindUpdateDto configFileFirstKind);

        /// <summary>
        /// 删除
        /// </summary>
        int DeleteFirstkingd(short ffk_id);
    }
}
