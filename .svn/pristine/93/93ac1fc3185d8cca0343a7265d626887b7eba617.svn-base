using AutoMapper;
using Domain.Entity;
using Domain.Repository;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Application.ConfigPublicCharService
{
    public class ConfigPublicCharService : IConfigPublicCharService
    {
        public readonly IConfigPublicCharRepository _configPublicCharRepository;
        public readonly IMapper mapper;
        public ConfigPublicCharService(IConfigPublicCharRepository configPublicCharRepository, IMapper mapper)
        {
            _configPublicCharRepository = configPublicCharRepository;
            this.mapper = mapper;
        }
        public List<ConfigPublicCharSelectDto> SelectByKind(string attributeKind)
        {
           List<ConfigPublicChar> configPublicChars = _configPublicCharRepository.SelectByKind(attributeKind);
           return mapper.Map<List<ConfigPublicCharSelectDto>>(configPublicChars);
        }
       public int DeleteByKind(ConfigPublicCharDeleteTitleDto attributeKindId)
        {
            return _configPublicCharRepository.TitleByKind(mapper.Map<ConfigPublicChar>(attributeKindId));
        }
        public int AddPublicChar(ConfigPublicCharAddDto dto)
        {
            // 检查同一类型下名称是否已存在
            if (_configPublicCharRepository.IsNameExists(dto.Attribute_kind, dto.Attribute_name))
            {
                return 0;
            }

            var entity = mapper.Map<ConfigPublicChar>(dto);
            return _configPublicCharRepository.Add(entity);
        }
        public List<ConfigPublicCharDto> GetAll()
        {
            List<ConfigPublicChar> configPublicChars = _configPublicCharRepository.GetAll();
            return mapper.Map<List<ConfigPublicCharDto>>(configPublicChars);
        }
    }
}
