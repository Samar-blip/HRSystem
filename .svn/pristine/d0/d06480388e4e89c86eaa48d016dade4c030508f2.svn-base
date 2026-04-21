using AutoMapper;
using Domain.Entity;
using Domain.Repository;

namespace Application.ConfigMajorService
{
    public class ConfigMajorService : IConfigMajorService
    {
        private readonly IConfigMajorRepository _majorRepository;
        private readonly IMapper _mapper;

        public ConfigMajorService(IConfigMajorRepository majorRepository, IMapper mapper)
        {
            _majorRepository = majorRepository;
            _mapper = mapper;
        }

        public List<ConfigMajorSelectDto> SelectByMajorKindId(string majorKindId)
        {
            List<ConfigMajor> majors = _majorRepository.SelectByMajorKindId(majorKindId);
            return _mapper.Map<List<ConfigMajorSelectDto>>(majors);
        }
        public List<ConfigMajorDto> SelectByMajorKind()
        {
            List<ConfigMajor> majors = _majorRepository.SelectByMajorKind();
            return _mapper.Map<List<ConfigMajorDto>>(majors);
        }
        public int AddMajor(ConfigMajorAddDto configMajor)
        {
            return _majorRepository.AddMajor(_mapper.Map<ConfigMajor>(configMajor));
        }
        public int DeleteMajor(ConfigMajorDeleteDto configMajorId)
        {
            return _majorRepository.DeleteMajor(_mapper.Map<ConfigMajor>(configMajorId));
        }
        public string GenerateMajorId(string majorKindId)
        {
            // 获取该分类下最大的职位编号
            var maxId = _majorRepository.GetMaxMajorId(majorKindId);
            if (string.IsNullOrEmpty(maxId))
            {
                return "01";
            }
            var num = int.Parse(maxId) + 1;
            return num.ToString().PadLeft(2, '0');
        }
    }
}