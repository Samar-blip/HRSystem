using AutoMapper;
using Domain.Entity;
using Domain.Repository;

namespace Application.ConfigMajorKindService
{
    public class ConfigMajorKindService : IConfigMajorKindService
    {
        private readonly IConfigMajorKindRepository _majorKindRepository;
        private readonly IMapper _mapper;

        public ConfigMajorKindService(IConfigMajorKindRepository majorKindRepository, IMapper mapper)
        {
            _majorKindRepository = majorKindRepository;
            _mapper = mapper;
        }

        public List<ConfigMajorKindSelectDto> SelectAll()
        {
            List<ConfigMajorKind> majorKinds = _majorKindRepository.SelectAll();
            return _mapper.Map<List<ConfigMajorKindSelectDto>>(majorKinds);
        }
       public int DeleteMajorKind(ConfigMajorKindDeleteDto configMajorKindId)
        {
            return _majorKindRepository.DeleteMajorKind(_mapper.Map<ConfigMajorKind>(configMajorKindId));
        }
        public int AddMajorKind(ConfigMajorKindAddDto configMajorKind)
        {
            return _majorKindRepository.AddMajorKind(_mapper.Map<ConfigMajorKind>(configMajorKind));
        }
        public string GenerateMajorKindId()
        {
            var maxId = _majorKindRepository.GetMaxMajorKindId();
            if (string.IsNullOrEmpty(maxId))
            {
                return "01";
            }
            var num = int.Parse(maxId) + 1;
            return num.ToString().PadLeft(2, '0');
        }
    }
}