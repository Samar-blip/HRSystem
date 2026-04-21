using AutoMapper;
using Domain.Entity;
using Domain.Repository;

namespace Application.ConfigFileFirstKindService
{
    public class ConfigFileFirstKindService : IConfigFileFirstKindService
    {
        private readonly IConfig_file_first_kindResitory kindService;
        private readonly IMapper mapper;
        public ConfigFileFirstKindService(IConfig_file_first_kindResitory kindService, IMapper mapper)
        {
            this.kindService = kindService;
            this.mapper = mapper;
        }
        /// <summary>
        /// 查询所有（用于列表展示）
        /// </summary>
        public List<ConfigFileFirstKindDto> GetAll()
        {
            List<ConfigFileFirstKind> configFileFirstKinds = kindService.select();
            return mapper.Map<List<ConfigFileFirstKindDto>>(configFileFirstKinds);
        }

        /// <summary>
        /// 下拉框查询
        /// </summary>
        public List<ConfigFileFirstKindSelectDto> select()
        {
            List<ConfigFileFirstKind> configFileFirstKinds = kindService.select();
            return mapper.Map<List<ConfigFileFirstKindSelectDto>>(configFileFirstKinds);
        }

        /// <summary>
        /// 根据ID查询
        /// </summary>
        public ConfigFileFirstKindDto GetById(short ffk_id)
        {
            var entity = kindService.GetById(ffk_id);
            return mapper.Map<ConfigFileFirstKindDto>(entity);
        }

        /// <summary>
        /// 生成新的机构编号
        /// </summary>
        public string GenerateFirstKindId()
        {
            var maxId = kindService.GetMaxFirstKindId();
            if (string.IsNullOrEmpty(maxId))
            {
                return "01";
            }

            var num = int.Parse(maxId) + 1;
            return num.ToString().PadLeft(2, '0');
        }

        /// <summary>
        /// 添加I级机构
        /// </summary>
        public int AddFirstkingd(ConfigFileFirstKindAddDto configFileFirstKind)
        {
            // 检查编号是否存在
            if (kindService.IsIdExists(configFileFirstKind.First_kind_id))
            {
                return 0;
            }

            // 检查名称是否存在
            if (kindService.IsNameExists(configFileFirstKind.First_kind_name))
            {
                return 0;
            }

            var entity = mapper.Map<ConfigFileFirstKind>(configFileFirstKind);
            return kindService.Add(entity);
        }

        /// <summary>
        /// 修改I级机构
        /// </summary>
        public int UpdateFirstkingd(ConfigFileFirstKindUpdateDto configFileFirstKind)
        {
            // 检查是否存在
            var entity = kindService.GetById(configFileFirstKind.Ffk_id);
            if (entity == null)
            {
                return 0;
            }

            // 检查编号是否已被其他机构使用
            if (kindService.IsIdExists(configFileFirstKind.First_kind_id, configFileFirstKind.Ffk_id))
            {
                return 0;
            }

            // 检查名称是否已被其他机构使用
            if (kindService.IsNameExists(configFileFirstKind.First_kind_name, configFileFirstKind.Ffk_id))
            {
                return 0;
            }

            mapper.Map(configFileFirstKind, entity);
            return kindService.Update(entity);
        }

        /// <summary>
        /// 删除I级机构
        /// </summary>
        public int DeleteFirstkingd(short ffk_id)
        {
            // 检查是否存在
            var entity = kindService.GetById(ffk_id);
            if (entity == null)
            {
                return 0;
            }

            // 检查是否有下级机构
            if (kindService.HasChildren(entity.First_kind_id))
            {
                return 0;
            }

            return kindService.Delete(ffk_id);
        }

    }
}
