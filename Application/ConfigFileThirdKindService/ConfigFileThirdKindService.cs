using AutoMapper;
using Domain.Entity;
using Domain.Repository;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Application.ConfigFileThirdKindService
{
    public class ConfigFileThirdKindService : IConfigFileThirdKindService
    {
        private readonly IConfigFilethirdKindRepository _thirdKindRepo;
        private readonly IMapper _mapper;

        public ConfigFileThirdKindService(IConfigFilethirdKindRepository thirdKindRepo, IMapper mapper)
        {
            _thirdKindRepo = thirdKindRepo;
            _mapper = mapper;
        }

        public List<ConfigFileThirdKindSelectDto> SelectThirdKind(string firstId, string secondId)
        {
            List<ConfigFileThirdKind> thirdKind = _thirdKindRepo.SelectIII(firstId, secondId);
            return _mapper.Map<List<ConfigFileThirdKindSelectDto>>(thirdKind);
        }

        /// <summary>
        /// 查询所有III级机构
        /// </summary>
        public List<ConfigFileThirdKindDto> GetAll()
        {
            List<ConfigFileThirdKind> list = _thirdKindRepo.GetAll();
            return _mapper.Map<List<ConfigFileThirdKindDto>>(list);
        }

        /// <summary>
        /// 根据ID查询
        /// </summary>
        public ConfigFileThirdKindDto GetById(short ftk_id)
        {
            var entity = _thirdKindRepo.GetById(ftk_id);
            return _mapper.Map<ConfigFileThirdKindDto>(entity);
        }

        /// <summary>
        /// 生成新编号（基于选中的II级机构）
        /// </summary>
        public string GenerateThirdKindId(string firstKindId, string secondKindId)
        {
            if (string.IsNullOrEmpty(firstKindId) || string.IsNullOrEmpty(secondKindId))
            {
                return "01";
            }

            var maxId = _thirdKindRepo.GetMaxThirdKindIdBySecondKind(firstKindId, secondKindId);
            if (string.IsNullOrEmpty(maxId))
            {
                return "01";
            }

            var num = int.Parse(maxId) + 1;
            return num.ToString().PadLeft(2, '0');
        }

        /// <summary>
        /// 添加
        /// </summary>
        public int AddThirdKind(ConfigFileThirdKindAddDto dto)
        {
            // 检查同一II级机构下编号是否存在
            if (_thirdKindRepo.IsIdExistsInSecondKind(dto.First_kind_id, dto.Second_kind_id, dto.Third_kind_id))
            {
                return 0;
            }

            // 检查同一II级机构下名称是否存在
            if (_thirdKindRepo.IsNameExistsInSecondKind(dto.First_kind_id, dto.Second_kind_id, dto.Third_kind_name))
            {
                return 0;
            }

            var entity = _mapper.Map<ConfigFileThirdKind>(dto);
            return _thirdKindRepo.Add(entity);
        }

        /// <summary>
        /// 修改
        /// </summary>
        public int UpdateThirdKind(ConfigFileThirdKindUpdateDto dto)
        {
            // 检查是否存在
            var entity = _thirdKindRepo.GetById(dto.Ftk_id);
            if (entity == null)
            {
                return 0;
            }

            // 检查同一II级机构下编号是否已被其他机构使用
            if (_thirdKindRepo.IsIdExistsInSecondKind(dto.First_kind_id, dto.Second_kind_id, dto.Third_kind_id, dto.Ftk_id))
            {
                return 0;
            }

            // 检查同一II级机构下名称是否已被其他机构使用
            if (_thirdKindRepo.IsNameExistsInSecondKind(dto.First_kind_id, dto.Second_kind_id, dto.Third_kind_name, dto.Ftk_id))
            {
                return 0;
            }

            _mapper.Map(dto, entity);
            return _thirdKindRepo.Update(entity);
        }

        /// <summary>
        /// 删除
        /// </summary>
        public int DeleteThirdKind(short ftk_id)
        {
            // 检查是否存在
            var entity = _thirdKindRepo.GetById(ftk_id);
            if (entity == null)
            {
                return 0;
            }

            return _thirdKindRepo.Delete(ftk_id);
        }
    }
}